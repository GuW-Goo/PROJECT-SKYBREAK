using UnityEngine;

public class Enemy_Move_Pattern_5 : MonoBehaviour
{
    //이동속도
    [SerializeField] private Enemy_Move_Speed speed;

    private void Start()
    {
        transform.position = new Vector3(-110, 0, Random.Range(80, 130));
        transform.rotation = Quaternion.Euler(0, -90, 0);
    }
    //추가 할것
    //직선으로 가다가 대각선으로 꺽기
    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-(speed.move_Speed * Time.deltaTime), 0, 0);
    }
}
