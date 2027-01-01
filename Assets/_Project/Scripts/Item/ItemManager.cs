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
        Instantiate(weaponItem, position, Quaternion.identity);
    }  
}
