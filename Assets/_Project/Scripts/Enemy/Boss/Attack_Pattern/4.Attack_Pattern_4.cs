using UnityEngine;
using UnityEngine.InputSystem.XR;
using System.Collections;
public class Attack_Pattern_4 : Attack_Pattern
{
    [SerializeField] Animator Animator;
    
    // ³»·ÁÂï´Â °ø°Ý¿¡¼­ 10°³ÀÇ ·£´ý Åº¸· »Ñ¸®±â 
    public override void Attack()
    {
        Animator.SetBool("Jump", true);
        StartCoroutine(Attack_Routine());
    }

    private IEnumerator Attack_Routine()
    {
        yield return new WaitForSeconds(2.42f);
        for (int i = 0; i <= 10; i++)
        {
            Instantiate(controller.GetBullet(3), new Vector3(controller.transform.position.x,0,30), Quaternion.identity);
            yield return new WaitForSeconds(0.1f);
        }
        Animator.SetBool("Jump", false);
        controller.Attack_Cool_Time();
        StopCoroutine(Attack_Routine());
    }
}
