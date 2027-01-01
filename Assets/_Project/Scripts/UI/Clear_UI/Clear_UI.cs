using UnityEngine;

public class Clear_UI : MonoBehaviour
{
    [SerializeField] private GameObject clearUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clearUI.SetActive(false);    
    }
    public void GameClear()
    {
        clearUI.SetActive(true);
    }
}
