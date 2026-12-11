using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Setting")]
    [SerializeField] private Enemy_Spawner spawner;
    [SerializeField] private int scorePerEnemy = 100;

    private int currentScore;

    public int CurrentScore => currentScore;

    public event Action<int> OnScoreChanged;

    private void OnEnable()
    {
        spawner.OnEnemyDied += AddScore;
    }

    private void OnDisable()
    {
        spawner.OnEnemyDied -= AddScore;
    }

    private void AddScore()
    {
        currentScore += scorePerEnemy;
        OnScoreChanged?.Invoke(currentScore);
    }
}
