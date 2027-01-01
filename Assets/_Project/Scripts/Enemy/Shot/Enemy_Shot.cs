using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Enemy_Shot : MonoBehaviour
{
    public GameObject shoter;
    public GameObject bullet;

    private Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    //투사체 발사
    public void fire()
    {
        EnemyBulletPoolManager.Instance.Get(bullet, shoter.transform.position, shoter.transform.rotation);
    }
}
