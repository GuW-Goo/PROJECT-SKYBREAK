using UnityEngine;

public class VisibilityNotifier : MonoBehaviour
{
    private IReturnable returnable;

    private void Awake()
    {
        returnable = GetComponentInParent<IReturnable>();
    }

    private void OnBecameInvisible()
    {
        returnable?.Return();
    }
}
