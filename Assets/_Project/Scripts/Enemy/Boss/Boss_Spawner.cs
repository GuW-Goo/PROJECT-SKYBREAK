
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;


public class Boss_Spawner : MonoBehaviour
{
    // ==============================
    // [Original] 보스 및 웨이브 Object 리스트
    // ==============================

    [SerializeField] private List<GameObject> Boss_Prefab = new List<GameObject>();

    [SerializeField] private List<GameObject> MiniOrWave = new List<GameObject>();

    [SerializeField] private List<GameObject> warningText = new List<GameObject>();


    // ==============================
    // [Original] 생성 순서 관리
    // ==============================

    private int bossCount;
    private int bossCheck;


    // ==============================
    // [Original Modified] 현재 활성화된 전투 오브젝트
    // ==============================

    private GameObject currentEncounter;

    // Wave 생성 카운트 - HP를 증가시키기 위한 변수 
    private int waveSpawnCount = 0;
    // 기본 Wave_Enemy 체력
    private float waveBaseHP = 100f;
    private float waveHPIncrease = 200f;
    // 각각 죽었을때 발생하는 이벤트
    public event Action OnBossDied;
    public event Action<Vector3> OnWaveClear;


    public bool IsEncounterActive =>
        currentEncounter != null && currentEncounter.activeSelf;

    // 보스 생성 가능 여부
    public bool CanSpawnBoss =>
        bossCount < bossCheck;

    // 웨이브 생성 가능 여부
    public bool CanSpawnWave =>
        MiniOrWave.Count > 0;


    // ==============================
    // [Original Modified] 초기화
    // ==============================

    private void Awake()
    {
        bossCount = 0;

        bossCheck = Boss_Prefab.Count;

        // 경고 메시지 초기화
        SetWarning(true, false);
        SetWarning(false, false);
    }


    // ==============================
    // [Added] 보스 등장
    // ==============================
    private void HandleBossDied()
    {
        OnBossDied?.Invoke();
    }
    private void HandleWaveClear(Vector3 position)
    {
        OnWaveClear?.Invoke(position);
    }

    public bool SpawnBoss()
    {
        if (IsEncounterActive)
            return false;

        if (!CanSpawnBoss)
            return false;

        GameObject boss = Boss_Prefab[bossCount];

        // [Added] 보스 사망 이벤트 구독
        Spider_Controller controller = boss.GetComponent<Spider_Controller>();

        if (controller != null)
        {
            controller.OnDied += HandleBossDied;
        }

        if (!ActivateObject(boss))
            return false;

        bossCount++;

        Debug.Log($"Boss Spawn : {boss.name}");

        return true;
    }


    // ==============================
    // [Added] 웨이브 등장
    // ==============================

    public bool SpawnWave()
    {
        if (IsEncounterActive)
            return false;

        if (!CanSpawnWave)
            return false;

        if (MiniOrWave.Count == 0)
            return false;

        // 랜덤 패턴 선택
        GameObject wavePrefab =
            MiniOrWave[UnityEngine.Random.Range(0, MiniOrWave.Count)];

        // HP 계산
        float currentHP = waveBaseHP + (waveSpawnCount * waveHPIncrease);

        // Wave 생성
        GameObject wave = Instantiate(wavePrefab);
        wave.SetActive(true);
        // 하위 Wave_Enemy 검색
        Wave_Enemy[] waveEnemies =
            wave.GetComponentsInChildren<Wave_Enemy>(true);

        if (waveEnemies.Length == 0)
        {
            Debug.LogError($"{wave.name} : Wave_Enemy를 찾을 수 없습니다.");

            Destroy(wave);
            return false;
        }

        // 각 Wave_Enemy에 HP 및 이벤트 적용
        foreach (Wave_Enemy enemy in waveEnemies)
        {
            enemy.OnWaveClear += HandleWaveClear;
            enemy.SetWaveHP(currentHP);
        }

        waveSpawnCount++;

        Debug.Log($"Wave Spawn : {wave.name} / HP : {currentHP}");

        return true;
    }


    // ==============================
    // [Added] 공통 오브젝트 활성화
    // ==============================

    private bool ActivateObject(GameObject obj)
    {
        if (obj == null)
            return false;

        if (obj.activeSelf)
        {
            Debug.LogWarning($"{obj.name}은 이미 활성화되어 있습니다.");
            return false;
        }

        currentEncounter = obj;

        obj.SetActive(true);

        return true;
    }


    // ==============================
    // [Added] 경고 메시지 관리
    // ==============================

    public void SetWarning(bool isBoss, bool active)
    {
        int index = isBoss ? 0 : 1;

        if (warningText == null || warningText.Count <= index)
            return;

        if (warningText[index] == null)
            return;

        warningText[index].SetActive(active);
    }
}
