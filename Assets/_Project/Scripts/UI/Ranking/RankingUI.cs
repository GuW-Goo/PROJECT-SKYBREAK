using System.Collections.Generic;
using TMPro;
using System.Linq;
using UnityEngine;

public class RankingUI : MonoBehaviour
{
    [Header("Ranking UI")]
    [SerializeField] private Transform rankingParent;
    [SerializeField] private RankingRowUI rankingPrefab;
    [SerializeField] private TMP_Text noRecordText;
    [SerializeField] private RankingDetailUI rankingDetailUI;

    [Header("My Record UI")]
    [SerializeField] private GameObject myRecordPanel;
    [SerializeField] private RankingRowUI myRecordUI;

    private const int MaxRankingCount = 10;

    private List<RankingRowUI> rankingRows = new List<RankingRowUI>();
    private RankingManager manager;

    private void Start()
    {
        manager = RankingManager.Instance;

        myRecordUI.OnSelected += HandleRecordSelected;

        UpdateRankingUI();
    }

    private void OnDestroy()
    {
        myRecordUI.OnSelected -= HandleRecordSelected;
    }

    private void UpdateRankingUI()
    {
        IReadOnlyList<RankingRecord> records = manager.Records;

        // 내 기록 표시 유무
        myRecordPanel.SetActive(manager.ShowMyRecord);

        if (records.Count == 0)
        {
            noRecordText.gameObject.SetActive(true);
            return;
        }

        noRecordText.gameObject.SetActive(false);

        // 저장된 전체 기록 정렬 ( Score, 클리어타임, 클리어날짜 순으로 정렬함)
        List<RankingRecord> sortedRecords = records
            .OrderByDescending(record => record.Score)
            .ThenBy(record => record.PlayTime)
            .ThenBy(record => record.RecordDate)
            .ToList();

        // Top 10 출력
        List<RankingRecord> topRecords = sortedRecords
            .Take(MaxRankingCount)
            .ToList();

        // Prefab 생성
        for(int i = 0; i < Mathf.Min(MaxRankingCount, sortedRecords.Count); i++)
        {
            RankingRowUI row = Instantiate(rankingPrefab, rankingParent);

            row.SetRecord(i + 1, topRecords[i]);

            row.OnSelected += HandleRecordSelected;

            rankingRows.Add(row);
        }

        // 내 기록 업데이트
        if(manager.ShowMyRecord && manager.MyRecord != null)
        {
            int myRank = sortedRecords.IndexOf(manager.MyRecord) + 1;

            myRecordUI.SetRecord(myRank, manager.MyRecord);
        }
    }

    private void HandleRecordSelected(RankingRecord record)
    {
        rankingDetailUI.Show(record);
    }
}
