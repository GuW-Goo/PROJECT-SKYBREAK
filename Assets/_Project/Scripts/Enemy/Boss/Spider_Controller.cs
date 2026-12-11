using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class Spider_Controller : Spider_Attack_Controller, IDamageable
{
    // Animator 변수 컨트롤하기 위해 필요
    [SerializeField] private Animator animator;
    // 총 체력
    [SerializeField] private float hp;

    [SerializeField] private HitFlash hitFlash;

    public event Action OnDied;

    private BoxCollider collider;
    void Start()
    {
        collider = GetComponent<BoxCollider>();
        hitFlash = GetComponent<HitFlash>();
    }
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
            Die();
    }

    private void Die()
    {
        animator.SetBool("IsDead", true);
        collider.enabled = false;
        // Spider_Attack_Controller와 호출 객체 넘버가 달라 코루틴이 정지하지 않아 추가한 코드
        // 실제 타입이 Spider_Attack_Controller인 컴포넌트만 찾아서 Coroutine을 정지시키는 코드
        Spider_Attack_Controller attack =
        GetComponents<Spider_Attack_Controller>()
        .FirstOrDefault(x => x.GetType() == typeof(Spider_Attack_Controller));
        // null에러 방지 코드
        if (attack != null)
        {
            attack.StopAttack();
        }
        OnDied?.Invoke();

    }
    private void OnTriggerEnter(Collider other)
    {
        hitFlash.PlayHitFlash();
    }

}
