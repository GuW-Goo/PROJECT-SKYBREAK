using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingDetailUI : MonoBehaviour
{
    [Header("Detail UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text recordDateText;
    [SerializeField] private TMP_Text playTimeText;
    [SerializeField] private TMP_Text clearWeaponText;
    [SerializeField] private TMP_Text clearWeaponLevelText;

    [Header("Weapon Info")]
    [SerializeField] private Transform weaponInfoParent;
    [SerializeField] private WeaponInfoItemUI weaponInfoPrefab;

    [Header("Button")]
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        closeButton.onClick.AddListener(Hide);
    }

    private void OnDestroy()
    {
        closeButton.onClick.RemoveListener(Hide);
    }

    public void Show(RankingRecord record)
    {
        if (recordDateText == null)
            return;

        gameObject.SetActive(true);

        finalScoreText.text = record.Score.ToString("D8");
        recordDateText.text = record.RecordDate;

        TimeSpan time = TimeSpan.FromSeconds(Math.Max(0f, record.PlayTime));

        playTimeText.text = $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";

        clearWeaponText.text = record.ClearWeaponType.ToString();
        clearWeaponLevelText.text = $"Lv.{record.ClearWeaponLevel}";

        UpdateWeaponLevels(record);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // 무기 레벨들 업데이트
    private void UpdateWeaponLevels(RankingRecord record)
    {
        // 기존 무기 레벨 제거
        foreach(Transform child in weaponInfoParent)
        {
            Destroy(child.gameObject);
        }

        if (record.WeaponLevels == null)
            return;

        // 무기 레벨 생성
        foreach(WeaponLevelRecord weapon in record.WeaponLevels)
        {
            if (weapon.WeaponType == WeaponType.None)
                continue;

            WeaponInfoItemUI item = Instantiate(weaponInfoPrefab, weaponInfoParent);

            item.SetData(weapon.WeaponType, weapon.Level);
        }
    }
}
