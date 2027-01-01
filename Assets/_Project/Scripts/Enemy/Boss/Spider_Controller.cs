using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class Spider_Controller : Spider_Attack_Controller, IDamageable
{
    // Animator ���� ��Ʈ���ϱ� ���� �ʿ�
    [SerializeField] private Animator animator;
    // �� ü��
    [SerializeField] private float hp;

    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private bool isBoss;
    public event Action OnDied;
    private BoxCollider boxCollider;

    
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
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
        boxCollider.enabled = false;
        // Coroutine 멈추기 위해 반드시 필요한것
        // 객체 실행 번호가 다르기 때문에 해당 객체 가져와서 정지시켜야함
        Spider_Attack_Controller attack =
        GetComponents<Spider_Attack_Controller>()
        .FirstOrDefault(x => x.GetType() == typeof(Spider_Attack_Controller));
        // null방지
        if (attack != null)
        {
            attack.StopAttack();
        }
        
        OnDied?.Invoke();
        //yield return new WaitForSeconds(2);
        //if (isBoss) 
        //    GameManager.Instance.GameClear();

    }
    public void SetHP(float value)
    {
        hp = value;
    }
    private void OnTriggerEnter(Collider other)
    {
        hitFlash.PlayHitFlash();
    }

}
