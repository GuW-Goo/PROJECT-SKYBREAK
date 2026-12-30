using System;
using UnityEngine;

public class Wave_Enemy : MonoBehaviour
{
    // 만들어야 할것1:
    // 마지막 자식 오브젝트 죽었을때 이벤트 발생시키기
    public event Action OnWaveClear;

    private int childCount;

    private void Start()
    {
        childCount = transform.childCount;
    }

    public void SetWaveHP(float hp)
    {
        Spider_Controller[] enemies =
            GetComponentsInChildren<Spider_Controller>(true);

        foreach (Spider_Controller enemy in enemies)
        {
            enemy.SetHP(hp);
        }
    }
    // 자식 오브젝트가 파괴될 때 호출
    private void OnTransformChildrenChanged()
    {
        Debug.Log("Wave Enemy Dead");
        childCount--;
        if (childCount == 0)
        {
            WaveClear();
        }
    }
    private void WaveClear()
    {
        Debug.Log("Wave Clear Active OnWaveClear Event");
        OnWaveClear?.Invoke();
        Destroy(gameObject);
    }
}
