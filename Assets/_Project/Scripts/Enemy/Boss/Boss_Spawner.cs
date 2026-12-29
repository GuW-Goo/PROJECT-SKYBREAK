
using System.Collections.Generic;
using UnityEngine;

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


    // ==============================
    // [Added] 현재 전투 상태
    // ==============================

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

    public bool SpawnBoss()
    {
        if (IsEncounterActive)
            return false;

        if (!CanSpawnBoss)
            return false;

        GameObject boss = Boss_Prefab[bossCount];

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

        // 리스트의 첫 번째 오브젝트 가져오기
        GameObject wave = MiniOrWave[Random.Range(0,MiniOrWave.Count)];

        if (!ActivateObject(wave))
            return false;

        //// 활성화 성공 후 리스트에서 제거
        //MiniOrWave.RemoveAt(0);

        Debug.Log($"Wave Spawn : {wave.name}");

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
