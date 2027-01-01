using System.Runtime.InteropServices;
using UnityEngine;

public class PooledVFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] particleSystems;
    [SerializeField] private bool autoReturn = true;

    private VFXPoolManager poolManager;
    private GameObject originalPrefab;

    private bool isPlaying;

    public bool IsInPool { get; private set; }

    private void Awake()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>(true);
    }

    public void Initialized(VFXPoolManager manager, GameObject prefab)
    {
        poolManager = manager;
        originalPrefab = prefab;
        IsInPool = true;
    }

    public void Play()
    {
        if(particleSystems == null || particleSystems.Length == 0)
        {
            Debug.LogWarning("ParticleSystem이 존재하지 않습니다.");
            isPlaying = false;
            return;
        }

        IsInPool = false;
        isPlaying = true;

        foreach(ParticleSystem particle in particleSystems)
        {
            particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particle.Play(true);
        }
            
    }

    private void Update()
    {
        if (!isPlaying || !autoReturn)
            return;

        foreach(ParticleSystem particle in particleSystems)
        {
            if(particle.IsAlive(true))
                return;
        }

        isPlaying = false;
        poolManager.ReturnVFX(originalPrefab, gameObject);
    }

    public void SetInPool()
    {
        IsInPool = true;
    }

    public void ReturnToPool()
    {
        if (IsInPool)
            return;

        isPlaying = false;

        foreach(ParticleSystem particle in particleSystems)
        {
            particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        poolManager.ReturnVFX(originalPrefab, gameObject);
    }
}
