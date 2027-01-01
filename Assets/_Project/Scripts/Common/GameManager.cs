using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private WeaponManager weaponManager;

    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject pauseCanvas;

    [SerializeField] private Enemy_Spawner enemySpawner;

    public GameState CurrentState { get; private set; }
    public float ElapsedTime { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        GameStart();
    }

    private void Start()
    {
        playerHealth.OnPlayerDied += GameOver;
        enemySpawner.OnBossDied += GameClear;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnPlayerDied -= GameOver;

        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (CurrentState == GameState.Playing)
            {
                GamePause();
                pauseCanvas.SetActive(true);
            }
            else if (CurrentState == GameState.Paused)
            {
                pauseCanvas.SetActive(false);
                GameResume();
            }
        }

        if (CurrentState != GameState.Playing)
            return;

        ElapsedTime += Time.deltaTime;
    }

    public void GameReady()
    {
        CurrentState = GameState.Ready;
    }

    public void GameStart()
    {
        CurrentState = GameState.Playing;
        ElapsedTime = 0f;
        Time.timeScale = 1f;
    }

    public void GamePause()
    {
        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void GameResume()
    {
        pauseCanvas.GetComponentInChildren<ButtonSelectionController>().ResetSelection();
        pauseCanvas.SetActive(false);
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void ChoosingWeapon()
    {
        CurrentState = GameState.Choosing;
        Time.timeScale = 0f;
    }

    private void GameOver()
    { 
        CurrentState = GameState.GameOver;
        Debug.Log("GameOver");

        // GameOver 씬전환
        GameSceneManager.Instance.LoadScene(SceneName.GameOver);

    }

    public void GameClear()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Cleared;
        Time.timeScale = 1f;

        Debug.Log("GameClear");

        RankingRecord record = CreateRankingRecord();

        RankingManager.Instance.PrepareClearRanking(record);

        GameSceneManager.Instance.LoadScene(SceneName.Ranking);
    }

    private RankingRecord CreateRankingRecord()
    {
        RankingRecord record = new RankingRecord();

        // 기본 기록 정보
        record.RecordDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        record.Score = scoreManager.CurrentScore;
        record.PlayTime = ElapsedTime;

        // 클리어 당시 장착 무기
        record.ClearWeaponType = weaponManager.CurrentWeaponType;
        record.ClearWeaponLevel = weaponManager.GetWeaponLevel(record.ClearWeaponType);

        // 전체 무기 레벨 기록
        record.WeaponLevels = new List<WeaponLevelRecord>();

        foreach(WeaponType type in Enum.GetValues(typeof(WeaponType)))
        {
            // 장착한 적이 있다면 해당 레벨, 없다면 lv.0으로 저장
            int level = weaponManager.IsWeaponAcquired(type)
                ? weaponManager.GetWeaponLevel(type)
                : 0;

            WeaponLevelRecord weaponRecord = new WeaponLevelRecord
            {
                WeaponType = type,
                Level = level
            };

            record.WeaponLevels.Add(weaponRecord);
        }

        return record;
    }
}
