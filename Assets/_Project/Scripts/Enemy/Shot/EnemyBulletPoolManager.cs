using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletPoolManager : MonoBehaviour
{
    public static EnemyBulletPoolManager Instance { get; private set; }

    [SerializeField] private Transform poolContainer;
    [SerializeField] private int initialSize = 20;

    private Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private Dictionary<GameObject, GameObject> originalPrefabs = new Dictionary<GameObject, GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Åº¸· Ç® »ý¼º
    public void CreatePool(GameObject prefab)
    {
        if (pools.ContainsKey(prefab))
            return;

        Queue<GameObject> pool = new Queue<GameObject>();

        for(int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateObject(prefab);
            pool.Enqueue(obj);
        }

        pools.Add(prefab, pool);
    }

    // Åº¸· »ý¼º
    private GameObject CreateObject(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, poolContainer);

        obj.SetActive(false);

        originalPrefabs[obj] = prefab;

        return obj;
    }

    // Åº¸· ´ë¿©
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            CreatePool(prefab);
        }

        GameObject obj;

        if (pools[prefab].Count > 0)
        {
            obj = pools[prefab].Dequeue();
        }
        else
        {
            obj = CreateObject(prefab);
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        return obj;
    }

    public void Return(GameObject obj)
    {
        if (!originalPrefabs.TryGetValue(obj, out GameObject prefab))
            return;

        if (!obj.activeSelf)
            return;

        obj.SetActive(false);
        obj.transform.SetParent(poolContainer);

        pools[prefab].Enqueue(obj);
    }
}
