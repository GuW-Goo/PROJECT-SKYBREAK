using System;
using UnityEngine;

public class Wave_Enemy : MonoBehaviour
{
    // 만들어야 할것1:
    // 마지막 자식 오브젝트 죽었을때 이벤트 발생시키기
    public event Action<Vector3> OnWaveClear;

    private int remainingEnemyCount;
    bool isClear = false;
    private void Start()
    {
        
        Spider_Controller[] enemies =
            GetComponentsInChildren<Spider_Controller>(true);

        remainingEnemyCount = enemies.Length;

        foreach (Spider_Controller enemy in enemies)
        {
            enemy.OnDied += () => HandleEnemyDied(enemy);
        }
    }

    public void SetWaveHP(float hp)
    {
        isClear = false;
        Spider_Controller[] enemies =
            GetComponentsInChildren<Spider_Controller>(true);

        foreach (Spider_Controller enemy in enemies)
        {
            enemy.SetHP(hp);
        }
    }
    // 자식 오브젝트가 파괴될 때 호출
    private void HandleEnemyDied(Spider_Controller enemy)
    {
        remainingEnemyCount--;

        if (remainingEnemyCount == 0)
        {
            WaveClear(enemy.transform.position);
        }
    }
    private void WaveClear(Vector3 position)
    {
        Debug.Log("Wave Clear");
        if(isClear==false)
            OnWaveClear?.Invoke(position);
        isClear = true;
        Destroy(gameObject);
    }
}
