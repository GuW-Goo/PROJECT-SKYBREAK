using UnityEngine;
using UnityEngine.UIElements;

public class ItemManager : MonoBehaviour
{
    [SerializeField] private Enemy_Spawner enemySpawner;
    [SerializeField] private GameObject bombItem;
    [SerializeField] private GameObject weaponItem;

    private void OnEnable()
    {
        enemySpawner.OnWaveClear += ItemSpawn;
    }

    private void OnDestroy()
    {
        enemySpawner.OnWaveClear -= ItemSpawn;
    }

    private void ItemSpawn(Vector3 position)
    {
        Vector3 spawnPosition = new Vector3(position.x, 0, position.z);
        Instantiate(weaponItem, spawnPosition, Quaternion.identity);
    }  
}
