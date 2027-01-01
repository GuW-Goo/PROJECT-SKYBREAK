using UnityEngine;

public abstract class Attack_Pattern : MonoBehaviour
{
    protected Spider_Attack_Controller controller;

    public abstract void Attack();

    public void SetController(Spider_Attack_Controller value)
    {
        controller = value;
    }

    protected GameObject SpawnBullet(int bulletIndex, Vector3 position, Quaternion rotation)
    {
        return EnemyBulletPoolManager.Instance.Get(controller.GetBullet(bulletIndex), position, rotation);
    }
}
