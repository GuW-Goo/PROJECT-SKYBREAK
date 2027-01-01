using UnityEngine;

public class CloudMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float returnPositionZ = -15f;

    private PooledVFX pooledVFX;

    private void Awake()
    {
        pooledVFX = GetComponent<PooledVFX>();
    }

    private void Update()
    {
        transform.position += Vector3.back * moveSpeed * Time.deltaTime;

        if(transform.position.z <= returnPositionZ)
        {
            pooledVFX.ReturnToPool();
        }
    }
}
