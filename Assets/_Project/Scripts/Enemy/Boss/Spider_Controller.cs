using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;
public class Spider_Controller : Spider_Attack_Controller, IDamageable
{
    // Animator 변수 컨트롤하기 위해 필요
    [SerializeField] private Animator animator;
    // 총 체력
    [SerializeField] private float hp;

    [SerializeField] private HitFlash hitFlash;

    public event Action OnDied;
    void Start()
    {
        hitFlash = GetComponent<HitFlash>();
        hp = 20000;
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
        StopAttack();
        OnDied?.Invoke();

    }
    private void OnTriggerEnter(Collider other)
    {
        hitFlash.PlayHitFlash();
    }

}
