using UnityEngine;
using System.IO;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; private set; }

    private RankingData rankingData = new RankingData();

    private string filePath;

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
}
