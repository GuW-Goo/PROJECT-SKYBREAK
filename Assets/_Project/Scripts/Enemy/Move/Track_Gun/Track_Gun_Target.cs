using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Track_Gun_Target : MonoBehaviour
{
    
    private void Update()
    {
        transform.localPosition = new Vector3(0, 2.5f, -1f);
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            Vector3 direction = playerObj.transform.position - transform.position;

            direction.y = 0f;

            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}