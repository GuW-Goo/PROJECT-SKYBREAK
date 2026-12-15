using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private Transform hpIconParent;
    [SerializeField] private GameObject hpIconPrefab;
    [SerializeField] private Sprite hpFullSprite;
    [SerializeField] private Sprite hpEmptySprite;

    [Header("Score")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TMP_Text scoreText;

    [Header("Play Time")]
    [SerializeField] private TMP_Text playTimeText;

    [Header("Bomb")]
    [SerializeField] private Transform bombIconParent;
    [SerializeField] private GameObject bombIconPrefab;
    [SerializeField] private Sprite bombFullSprite;
    [SerializeField] private Sprite bombEmptySprite;

    [Header("Weapon")]
    [SerializeField] private TMP_Text weaponNameText;
    [SerializeField] private TMP_Text weaponLevelText;

    [Header("Stats")]
    [SerializeField] private Transform commonStatParent;
    [SerializeField] private Transform weaponStatParent;
    [SerializeField] private GameObject statTextPrefab;

    [Header("Player Components")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerBomb playerBomb;
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private PlayerStatModifiers playerStats;

    [Header("Stat Data")]
    [SerializeField] private StatDataSO[] commonStatData;
    [SerializeField] private StatDataSO[] weaponStatData;

    private Image[] hpIcons;
    private Image[] bombIcons;

    private List<TMP_Text> commonStatTexts = new List<TMP_Text>();
    private List<TMP_Text> weaponStatTexts = new List<TMP_Text>();

    private int maxHealth;
    private int maxBomb;

    private void Start()
    {
        maxHealth = playerHealth.MaxHealth;
        maxBomb = playerBomb.MaxBomb;

        CreateHPIcons();
        CreateBombUI();
        UpdateScoreUI(0);
    }

    private void Update()
    {
        UpdatePlayTimeUI();
    }

    private void OnEnable()
    {
        playerHealth.OnPlayerHit += UpdateHpUI;
        playerBomb.OnUsedBomb += UpdateBombUI;
        weaponManager.OnWeaponInfoChanged += UpdateWeaponUI;
        playerStats.OnStatsChanged += UpdateStatsUI;
        scoreManager.OnScoreChanged += UpdateScoreUI;
    }

    private void OnDisable()
    {
        playerHealth.OnPlayerHit -= UpdateHpUI;
        playerBomb.OnUsedBomb -= UpdateBombUI;
        weaponManager.OnWeaponInfoChanged -= UpdateWeaponUI;
        playerStats.OnStatsChanged -= UpdateStatsUI;
        scoreManager.OnScoreChanged -= UpdateScoreUI;
    }

    private void CreateHPIcons()
    {
        hpIcons = new Image[maxHealth];

        for(int i = 0; i < maxHealth; i++)
        {
            GameObject icon = Instantiate(hpIconPrefab, hpIconParent);
            hpIcons[i] = icon.GetComponent<Image>();
        }
    }

    private void CreateBombUI()
    {
        bombIcons = new Image[maxBomb];

        for (int i = 0; i < maxBomb; i++)
        {
            GameObject icon = Instantiate(bombIconPrefab, bombIconParent);
            bombIcons[i] = icon.GetComponent<Image>();
        }
    }

    private void UpdateHpUI(int currentHealth)
    {
        for (int i = 0; i < maxHealth; i++)
        {
            if (i < currentHealth)
                hpIcons[i].sprite = hpFullSprite;
            else
                hpIcons[i].sprite = hpEmptySprite;
        }
    }

    private void UpdateBombUI(int currentBomb)
    {
        for (int i = 0; i < maxBomb; i++)
        {
            if (i < currentBomb)
                bombIcons[i].sprite = bombFullSprite;
            else
                bombIcons[i].sprite = bombEmptySprite;
        }
    }

    private void UpdateWeaponUI()
    {
        WeaponType currentWeapon = weaponManager.CurrentWeaponType;

        weaponNameText.text = currentWeapon.ToString();
        weaponLevelText.text = $"Lv. {weaponManager.GetWeaponLevel(currentWeapon)}";

        UpdateStatsUI();
    }

    private void UpdatePlayTimeUI()
    {
        float elapsedTime = GameManager.Instance.ElapsedTime;

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        playTimeText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateScoreUI(int score)
    {
        scoreText.text = score.ToString("D8");
    }

    private void CreateStatText(
        Transform parent,
        List<TMP_Text> textList,
        string statName,
        float value)
    {
        GameObject obj = Instantiate(statTextPrefab, parent);
        
        TMP_Text text = obj.GetComponent<TMP_Text>();
        text.text = $"{statName} {value:+0.##;-0.##;0}";

        textList.Add(text);
    }

    private void CreateCommonStats()
    {
        foreach(StatDataSO data in commonStatData)
        {
            float value = playerStats.CheckStat(data.StatType, WeaponType.None);
            CreateStatText(commonStatParent, commonStatTexts, data.StatName, value);
        }
    }

    private void CreateWeaponStats()
    {
        WeaponType currentWeapon = weaponManager.CurrentWeaponType;

        foreach(StatDataSO data in weaponStatData)
        {
            if (System.Array.IndexOf(data.TargetWeapons, currentWeapon) < 0)
                continue;

            float value = playerStats.CheckStat(data.StatType, currentWeapon);

            CreateStatText(weaponStatParent, weaponStatTexts, data.StatName, value);
        }
    }

    private void UpdateStatsUI()
    {
        Debug.Log("UpdateStatsUI ½ÇÇà");
        ClearStatsUI();

        CreateCommonStats();
        CreateWeaponStats();
    }

    private void ClearStatsUI()
    {
        foreach (Transform child in commonStatParent)
            Destroy(child.gameObject);

        foreach (Transform child in weaponStatParent)
            Destroy(child.gameObject);
    }
}
