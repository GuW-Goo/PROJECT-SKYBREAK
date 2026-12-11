using System.Collections.Generic;

[System.Serializable]
public class WeaponLevelRecord
{
    public WeaponType WeaponType;
    public int Level;
}

[System.Serializable]
public class RankingRecord
{
    public string RecordDate;
    public int Score;
    public float PlayTime;

    public WeaponType ClearWeaponType;
    public int ClearWeaponLevel;

    public List<WeaponLevelRecord> WeaponLevels;
}

[System.Serializable]
public class RankingData
{
    public List<RankingRecord> Records = new List<RankingRecord>();
}