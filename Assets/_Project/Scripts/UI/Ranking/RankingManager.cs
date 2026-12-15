using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; private set; }
    public RankingRecord MyRecord { get; private set; }
    public bool ShowMyRecord { get; private set; } = false;

    private RankingData rankingData = new RankingData();

    private string filePath;

    public IReadOnlyList<RankingRecord> Records => rankingData.Records;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        filePath = Path.Combine(Application.persistentDataPath, "RankingData.json");

        LoadRankingData();
    }

    public void AddRecord(RankingRecord record)
    {
        if (record == null)
            return;

        rankingData.Records.Add(record);

        SaveRankingData();
    }

    public void PrepareClearRanking(RankingRecord record)
    {
        if (record == null)
            return;

        AddRecord(record);

        MyRecord = record;
        ShowMyRecord = true;
    }

    public void PrepareNormalRanking()
    {
        MyRecord = null;
        ShowMyRecord = false;
    }

    private void SaveRankingData()
    {
        string json = JsonUtility.ToJson(rankingData, true);

        File.WriteAllText(filePath, json);

        Debug.Log("랭킹 데이터 저장 완료");
    }

    private void LoadRankingData()
    {
        if(!File.Exists(filePath))
        {
            rankingData = new RankingData();
            return;
        }

        string json = File.ReadAllText(filePath);

        rankingData = JsonUtility.FromJson<RankingData>(json);

        if (rankingData == null || rankingData.Records == null)
            rankingData = new RankingData();

        Debug.Log("랭킹 데이터 불러오기 완료");
    }





    // 테스트용 코드
    public void ClearRankingData()
    {
        rankingData.Records.Clear();

        MyRecord = null;
        ShowMyRecord = false;

        SaveRankingData();
    }
}
