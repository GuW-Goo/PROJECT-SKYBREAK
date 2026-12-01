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

    [Header("Player Components")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerBomb playerBomb;
    [SerializeField] private WeaponManager weaponManager;

    private Image[] hpIcons;
    private Image[] bombIcons;

    private int maxHealth;
    private int maxBomb;

    private void Start()
    {
        maxHealth = playerHealth.MaxHealth;
        maxBomb = playerBomb.MaxBomb;

        playerHealth.OnPlayerHit += UpdateHpUI;
        playerBomb.OnUsedBomb += UpdateBombUI;
        weaponManager.OnWeaponInfoChanged += UpdateWeaponUI;

        CreateHPIcons();
        CreateBombUI();
        UpdateScoreUI(0);
    }

    private void Update()
    {
        UpdatePlayTimeUI();
    }

    private void OnDisable()
    {
        playerHealth.OnPlayerHit -= UpdateHpUI;
        playerBomb.OnUsedBomb -= UpdateBombUI;
        weaponManager.OnWeaponInfoChanged -= UpdateWeaponUI;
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
}
