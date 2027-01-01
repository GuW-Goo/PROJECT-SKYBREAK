using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Setting")]
    [SerializeField] private Enemy_Spawner spawner;
    [SerializeField] private int scorePerEnemy = 100;
    [SerializeField] private int scorePerWave = 1000;
    [SerializeField] private int scorePerBoss = 3000;

    private int currentScore;

    public int CurrentScore => currentScore;

    public event Action<int> OnScoreChanged;

    private void OnEnable()
    {
        spawner.OnEnemyDied += HandleEnemyDied;
        spawner.OnWaveClear += HandleWaveClear;
        spawner.OnBossDied += HandleBossClear;
    }

    private void OnDisable()
    {
        spawner.OnEnemyDied -= HandleEnemyDied;
        spawner.OnWaveClear -= HandleWaveClear;
        spawner.OnBossDied -= HandleBossClear;
    }

    private void HandleEnemyDied()
    {
        AddScore(scorePerEnemy);
    }

    private void HandleWaveClear(Vector3 position)
    {
        AddScore(scorePerWave);
    }

    private void HandleBossClear()
    {
        AddScore(scorePerBoss);
    }

    private void AddScore(int Score)
    {
        currentScore += Score;
        OnScoreChanged?.Invoke(currentScore);
    }
}
