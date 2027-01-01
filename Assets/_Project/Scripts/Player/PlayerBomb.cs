using System;
using System.Collections;
using UnityEngine;

public class PlayerBomb : MonoBehaviour
{
    [Header("bomb")]
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private int bombDamage = 50;

    [Header("Launch Settings")]
    [SerializeField] private float launchDistance = 15f;
    [SerializeField] private float launchDutation = 1.0f;
    [SerializeField] private AnimationCurve launchCurve = 
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Flash")]
    [SerializeField] private ScreenFlash flash;

    private int maxBomb;
    private int currentBomb;

    private bool isLaunching;

    public int MaxBomb => maxBomb;
    public int CurrentBomb => currentBomb;

    public event Action<int> OnUsedBomb;
    
    private void Awake()
    {
        maxBomb = playerData.MaxBombCount;
        currentBomb = maxBomb;

        isLaunching = false;
    }

    public void UseBomb()
    {
        if (isLaunching || currentBomb <= 0 || bombPrefab == null || firePoint == null)
            return;

        currentBomb--;
        OnUsedBomb?.Invoke(currentBomb);

        StartCoroutine(LaunchBomb());

        Debug.Log($"UseBomb, currentBomb : {currentBomb}");
    }

    public void TakeBomb()
    {
        if (currentBomb == maxBomb)
        {
            Debug.Log("폭탄이 최대입니다.");
            return;
        }
        
        currentBomb++;

        Debug.Log($"TakeBomb, currentBomb : {currentBomb}");
    }

    private IEnumerator LaunchBomb()
    {
        isLaunching = true;

        Quaternion rotationOffset = Quaternion.Euler(90f, 0f, 0f);
        GameObject bomb = Instantiate(bombPrefab, firePoint.position, firePoint.rotation * rotationOffset);

        Vector3 startPosition = bomb.transform.position;
        Vector3 direction = firePoint.forward;

        float elapsedTime = 0f;


        while(elapsedTime < launchDutation)
        {
            elapsedTime += Time.deltaTime;

            float normalizedTime = Mathf.Clamp01(elapsedTime / launchDutation);

            float curveValue = launchCurve.Evaluate(normalizedTime);

            bomb.transform.position = startPosition + direction * (launchDistance * curveValue);

            yield return null;
        }

        Destroy(bomb);

        flash.PlayFlash();

        // 모든 적 탄막 제거
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Enemy_Bullet");
        foreach (GameObject bullet in bullets)
        {
            Destroy(bullet);
        }

        // 모든 적 데미지
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject target in targets)
        {
            if (target.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(bombDamage);
            }
        }

        isLaunching = false;
    }

}
