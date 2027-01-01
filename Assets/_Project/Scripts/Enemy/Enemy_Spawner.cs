
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spawner : MonoBehaviour
{
    // ==============================
    // [Original] 일반 적 관리
    // ==============================

    // 적들 prefab 리스트
    [SerializeField] private List<GameObject> enemy_List = new List<GameObject>();

    // 패턴 리스트 확인하기 위한 변수
    private int pattern_List;

    // 시간당 적들 생성하기 위한 초 카운트
    private float spawn_Count;

    // 적 패턴 조절하기 위한 변수
    private int upgrade;


    // ==============================
    // [Original] 이벤트들
    // ==============================

    public event Action OnEnemyDied;
    public event Action OnBossDied;
    public event Action<Vector3> OnWaveClear;


    // ==============================
    // [Added] Boss_Spawner 연결
    // ==============================

    [Header("Boss Spawner")]
    [SerializeField] private Boss_Spawner bossSpawner;


    // ==============================
    // [Added] 보스 및 웨이브 시간 관리
    // ==============================

    [Header("Encounter Time")]
    [SerializeField] private float bossSpawnTime = 600f;
    [SerializeField] private float waveSpawnTime = 900f;

    [SerializeField] private float warningDuration = 3f;

    private float nextBossTime;
    private float nextWaveTime;


    // ==============================
    // [Added] 초기화
    // ==============================

    void Start()
    {
        // 기본 단계
        upgrade = 1;

        // 5초당 한번 생성
        spawn_Count = 3f;

        // 적 프리팹이 존재하는지 확인
        if (enemy_List.Count > 0 && enemy_List[0] != null)
        {
            // 첫 번째 오브젝트에서 패턴 개수 확인
            pattern_List =
                enemy_List[0].GetComponents<Enemy_Move_Pattern>().Length;
        }
        else
        {
            Debug.LogWarning("Enemy List가 비어 있습니다.");
        }

        // 업그레이드 최대 범위 확인
        if (enemy_List.Count > 0)
        {
            upgrade = 1;
        }

        // 보스 및 웨이브 최초 등장 시간 설정
        nextBossTime = Time.time + bossSpawnTime;
        nextWaveTime = Time.time + waveSpawnTime;

        bossSpawner.OnBossDied += HandleBossDied;
        bossSpawner.OnWaveClear += HandleWaveClear;

        // 패턴 증가 코루틴
        StartCoroutine(PatternUpgrade());

        // 일반 적 생성 코루틴
        StartCoroutine(SpawnRoutine());

        // 보스 및 웨이브 관리 코루틴
        StartCoroutine(EncounterRoutine());
    }

    // 일반 적 난이도 증가
    // 등장하는 적 리스트 증가
    private IEnumerator PatternUpgrade()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);

            int maxUpgrade = Mathf.Min(enemy_List.Count, pattern_List);

            if (upgrade >= maxUpgrade)
            {
                yield break;
            }

            upgrade++;
        }
    }


    //일반 적 생성 루틴
    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawn_Count);

            SpawnEnemy();
        }
    }

    // 사망 이벤트 구독
    private void HandleEnemyDied()
    {
        OnEnemyDied?.Invoke();
    }

    private void HandleBossDied()
    {
        OnBossDied?.Invoke();
    }

    private void HandleWaveClear(Vector3 position)
    {
        OnWaveClear?.Invoke(position);
    }

    // 일반 적 생성
    private void SpawnEnemy()
    {
        if (enemy_List.Count == 0 || upgrade <= 0)
            return;

        // 생성 가능한 적 중 랜덤 선택
        int enemyIndex = UnityEngine.Random.Range(0, upgrade);

        GameObject spawnedEnemy = Instantiate(enemy_List[enemyIndex]);

        // 생성한 적들의 패턴 선택
        Enemy_Pattern_Controller patternController =
            spawnedEnemy.GetComponent<Enemy_Pattern_Controller>();

        if (patternController != null)
        {
            int patternCount = spawnedEnemy.GetComponents<Enemy_Move_Pattern>().Length;

            if (patternCount > 0)
            {
                int patternIndex = UnityEngine.Random.Range(
                    0,
                    Mathf.Min(upgrade, patternCount)
                );

                patternController.selectPattern(patternIndex);
            }
        }

        // 적 사망 이벤트 연결
        Enemy_Controller enemyController =
            spawnedEnemy.GetComponent<Enemy_Controller>();

        if (enemyController != null)
        {
            enemyController.OnDied += HandleEnemyDied;
        }
    }
    // 보스 or 웨이브 생성
    private IEnumerator EncounterRoutine()
    {
        while (true)
        {
            // Boss_Spawner가 연결되지 않았다면 대기
            if (bossSpawner == null)
            {
                Debug.Log("연결안됨");
                yield return null;
                continue;
            }

            // 현재 보스 또는 웨이브가 진행 중이면 대기
            if (bossSpawner.IsEncounterActive)
            {
                Debug.Log("현재 진행중");
                yield return null;
                continue;
            }

            // 보스 등장 조건
            bool canSpawnBoss =
                bossSpawner.CanSpawnBoss &&
                Time.time >= nextBossTime;

            // 웨이브 등장 조건
            bool canSpawnWave =
                bossSpawner.CanSpawnWave &&
                Time.time >= nextWaveTime;

            // 보스 우선 등장
            if (canSpawnBoss)
            {
                bossSpawner.SetWarning(true, true);

                yield return new WaitForSeconds(warningDuration);

                bossSpawner.SetWarning(true, false);

                // 경고 도중 다른 전투가 시작되지 않았는지 확인
                if (!bossSpawner.IsEncounterActive &&
                    bossSpawner.SpawnBoss())
                {
                    nextBossTime = Time.time + bossSpawnTime;
                }
            }
            // 보스가 없거나 등장 조건이 아니라면 웨이브 확인
            else if (canSpawnWave)
            {
                bossSpawner.SetWarning(false, true);

                yield return new WaitForSeconds(warningDuration);

                bossSpawner.SetWarning(false, false);

                if (!bossSpawner.IsEncounterActive &&
                    bossSpawner.SpawnWave())
                {
                    nextWaveTime = Time.deltaTime + waveSpawnTime;
                }


            }

            

            yield return null;
        }
    }
}


//public class Enemy_Spawner : MonoBehaviour
//{
//    //적들 prefab리스트
//    [SerializeField] private List<GameObject> enemy_List = new List<GameObject>();
//    // Boss_Spawner연결하기
//    [Header("Boss Spawner")]
//    [SerializeField] private Boss_Spawner bossSpawner;

//    //패턴 리스트 확인하기 위한 변수
//    private int pattern_List;

//    //시간당 적들 생성하기위한 초 카운트
//    private float spawn_Count;

//    // 적 패턴 조절하기위한 변수
//    private int upgrade;

//    // 보스or웨이브 소환 카운트
//    [SerializeField] private float bossSpawnTime = 60f;
//    [SerializeField] private float waveSpawnTime = 10f;
//    // 
//    private float warningDuration = 3f;
//    // 이벤트 할당
//    public event Action OnEnemyDied;


//    //초기화
//    void Start()
//    {
//        //기본단계
//        upgrade = 0;
//        // 5초당 한번 생성 하도록 설정
//        spawn_Count = 5;
//        // 갯수확인 어차피 적 패턴을 다가지고 있을테니 0번째 오브젝트에서 갯수 확인
//        pattern_List = enemy_List[0].GetComponents<Enemy_Move_Pattern>().Length;
//        // 패턴 변수 증가 
//        StartCoroutine(PatternUpgrade());
//        // 생성 코루틴 시작
//        StartCoroutine(SpawnRoutine());

//    }
//    // 패턴 증가
//    private IEnumerator PatternUpgrade()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(60);//60초 간격으로 출현적 종류 증가
//            if (upgrade == pattern_List)
//            {
//                StopCoroutine(PatternUpgrade());//코루틴 멈추기
//                break;//반복문 종료
//            }
//            upgrade++;
//        }
//    }

//    private IEnumerator SpawnRoutine()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(spawn_Count);
//            SpawnEnemy();
//        }
//    }
//    private void SubscribeEnemy()
//    {
//        OnEnemyDied?.Invoke();
//    }
//    //적 생성
//    private void SpawnEnemy()
//    {
//        //생성
//        GameObject spawnedEnemy = Instantiate(enemy_List[UnityEngine.Random.Range(0,upgrade)]);
//        //생성한 적들의 패턴 선택
//        Enemy_Pattern_Controller patternController = spawnedEnemy.GetComponent<Enemy_Pattern_Controller>();
//        patternController.selectPattern(UnityEngine.Random.Range(0,upgrade));
//        Enemy_Controller enemyController = spawnedEnemy.GetComponent<Enemy_Controller>();
//        enemyController.OnDied += SubscribeEnemy;

//    }
//}
