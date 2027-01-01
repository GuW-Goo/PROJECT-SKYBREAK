using UnityEngine;

public class Attack_Pattern_1 : Attack_Pattern
{
    // 직선 탄막 1개씩 발사
    public override void Attack()
    {
        SpawnBullet(0, controller.GetSShoter(0).position, Quaternion.identity);
        SpawnBullet(0, controller.GetSShoter(1).position, Quaternion.identity);
        controller.Attack_Cool_Time();
    }
}
