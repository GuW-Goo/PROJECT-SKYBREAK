using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingRowUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text dateText;
    [SerializeField] private TMP_Text playTimeText;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField] private Button button;

    private RankingRecord currentRecord;

    public event Action<RankingRecord> OnSelected;

    private void Awake()
    {
        if (button == null)
            return;

        button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        if (button == null)
            return;

        button.onClick.RemoveListener(HandleClick);
    }

    public void SetRecord(int rank, RankingRecord record)
    {
        if (record == null)
            return;

        currentRecord = record;

        TimeSpan time = TimeSpan.FromSeconds(Math.Max(0f, record.PlayTime));

        rankText.text = $"{rank}À§";
        dateText.text = record.RecordDate;
        playTimeText.text = $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
        scoreText.text = $"{record.Score:D8}";

        if(button != null)
        {
            button.interactable = true;
        }
    }

    private void HandleClick()
    {
        if (currentRecord == null) 
            return;

        OnSelected?.Invoke(currentRecord);
    }
}
