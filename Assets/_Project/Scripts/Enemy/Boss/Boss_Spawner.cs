using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Spawner : MonoBehaviour
{
    // 보스 Object 리스트
    [SerializeField] private List<GameObject> Boss_Prefab = new List<GameObject>();
    [SerializeField] private GameObject warningText;
    private int bossCheck; // 총 보스 object 갯수
    private int bossCount; // 현재 보스 
    void Start()
    {
        bossCount = 0; // 처음 보스 부터 소환하기 위해 0으로 초기화
        bossCheck = Boss_Prefab.Count; // Spawner에 존재하는 보스 갯수 카운트
        StartCoroutine(ActiveBoss()); // 보스 소환 카운트 다운시작
    }

    private IEnumerator ActiveBoss() // 반복문 실행하기 위해서 코루틴으로 설정
    {
        while(true) // 일단 무한 반복
        {
            if (bossCount == bossCheck) // 모든 보스 소환했는지 확인
            {
                StopCoroutine(ActiveBoss());
                break;
            }
            yield return new WaitForSeconds(10); // 100초에 한번식 실행
            warningText.SetActive(true);
            yield return new WaitForSeconds(3);
            warningText.SetActive(false);
            Boss_Prefab[bossCount].SetActive(true); // 순서대로 보스 Active
            bossCount++; // 다음 순서 대기
            
        }
    }
}
