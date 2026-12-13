
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Spawner : MonoBehaviour
{
    // [기존] 보스 및 웨이브 Object 리스트
    [SerializeField] private List<GameObject> Boss_Prefab = new List<GameObject>();
    [SerializeField] private List<GameObject> MiniOrWave = new List<GameObject>();

    [SerializeField] private List<GameObject> warningText = new List<GameObject>();

    // [추가] 생성 간격
    [SerializeField] private float bossSpawnTime = 60f;
    [SerializeField] private float waveSpawnTime = 10f;

    // [추가] 현재 활성화된 전투 오브젝트
    private GameObject currentEncounter;

    // [추가] 다음 생성 가능 시간
    private float nextBossTime;
    private float nextWaveTime;

    // [기존] 생성 순서 관리
    private int bossCount;
    private int bossCheck;

    void Start()
    {
        bossCount = 0;
        waveCount = 0;

        bossCheck = Boss_Prefab.Count;

        warningText[0].SetActive(false);
        warningText[1].SetActive(false);
        // [추가] 최초 생성 시간 설정
        nextBossTime = Time.time + bossSpawnTime;
        nextWaveTime = Time.time + waveSpawnTime;

        StartCoroutine(EncounterRoutine());
    }

    // [추가] 보스 및 웨이브 통합 관리
    private IEnumerator EncounterRoutine()
    {
        while (true)
        {
            // 현재 전투 오브젝트가 존재하고 활성화되어 있다면 대기
            if (currentEncounter != null && currentEncounter.activeSelf)
            {
                yield return null;
                continue;
            }

            // 현재 전투가 종료되었으므로 참조 초기화
            currentEncounter = null;

            // 생성 가능한 보스 확인
            bool canSpawnBoss = bossCount < bossCheck &&
                                Time.time >= nextBossTime;

            // 생성 가능한 웨이브 확인
            bool canSpawnWave = MiniOrWave.Count > 0 &&
                                Time.time >= nextWaveTime;

            // 보스 생성 조건이 충족되면 보스 우선 생성
            if (canSpawnBoss)
            {
                yield return StartCoroutine(SpawnBoss());
            }
            // 보스 조건이 아니면 웨이브 확인
            else if (canSpawnWave)
            {
                yield return StartCoroutine(SpawnWave());
            }

            yield return null;
        }
    }

    // [추가] 보스 생성
    private IEnumerator SpawnBoss()
    {
        warningText[0].SetActive(true);

        yield return new WaitForSeconds(3f);

        warningText[0].SetActive(false);

        currentEncounter = Boss_Prefab[bossCount];

        currentEncounter.SetActive(true);

        bossCount++;

        nextBossTime = Time.time + bossSpawnTime;
    }

    // [추가] 웨이브 생성
    private IEnumerator SpawnWave()
    {
        warningText[1].SetActive(true);

        yield return new WaitForSeconds(3f);

        warningText[1].SetActive(false);

        // 리스트의 첫 번째 오브젝트 가져오기
        currentEncounter = MiniOrWave[0];

        // 리스트에서 제거
        MiniOrWave.RemoveAt(0);

        // 오브젝트 활성화
        currentEncounter.SetActive(true);

        nextWaveTime = Time.time + waveSpawnTime;
    }
}
