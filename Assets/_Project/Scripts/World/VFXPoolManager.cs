using System.Collections.Generic;
using UnityEngine;

public class VFXPoolManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int intialPoolSize = 10;
    [SerializeField] private Transform vfxContainer;

    private Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();

    private void Awake()
    {
        if(vfxContainer == null)
        {
            Debug.LogError("VFXPoolManager의 vfxContainer를 설정해주세요");
            return;
        }
    }

    public GameObject GetVFX(GameObject originalPrefab)
    {
        if(!pools.ContainsKey(originalPrefab))
            CreatePool(originalPrefab);

        Queue<GameObject> pool = pools[originalPrefab];

        GameObject vfx;

        if(pool.Count > 0)
            vfx = pool.Dequeue();
        else
            vfx = CreateVFX(originalPrefab);

        vfx.SetActive(true);
        vfx.GetComponent<PooledVFX>().Play();

        return vfx;
    }

    private GameObject CreateVFX(GameObject originalPrefab)
    {
        GameObject vfx;
        vfx = Instantiate(originalPrefab, vfxContainer);

        PooledVFX pooledVfx = vfx.GetComponent<PooledVFX>();
        pooledVfx.Initialized(this, originalPrefab);
        
        return vfx;
    }

    private void CreatePool(GameObject originalPrefab)
    {
        pools.Add(originalPrefab, new Queue<GameObject>());

        Queue<GameObject> pool = pools[originalPrefab];

        for(int i = 0; i < intialPoolSize; i++)
        {
            GameObject vfx = CreateVFX(originalPrefab);
            vfx.SetActive(false);
            pool.Enqueue(vfx);
        }
    }

    public void ReturnVFX(GameObject originalPrefab, GameObject vfx)
    {
        if (!pools.TryGetValue(originalPrefab, out Queue<GameObject> pool))
        {
            Debug.LogWarning("등록되지 않은 VFX 프리팹입니다.");
            return;
        }

        PooledVFX pooledVFX = vfx.GetComponent<PooledVFX>();

        if (pooledVFX == null || pooledVFX.IsInPool)
        {
            Debug.Log("이미 반환된 VFX 이거나 PooledVFX가 없습니다.");
            return;
        }

        vfx.SetActive(false);

        vfx.transform.SetParent(vfxContainer);
        vfx.transform.localPosition = Vector3.zero;
        vfx.transform.localRotation = Quaternion.identity;

        pooledVFX.SetInPool();
        pool.Enqueue(vfx);
    }
}
