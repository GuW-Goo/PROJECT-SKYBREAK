using UnityEngine;

public class SceneButtonHandler : MonoBehaviour
{
    public void LoadMainMenu()
    {
        GameSceneManager.Instance.LoadScene(SceneName.MainMenu);
    }

    public void StartGame()
    {
        GameSceneManager.Instance.LoadScene(SceneName.Playing);
    }

    public void RestartGame()
    {
        GameSceneManager.Instance.LoadScene(SceneName.Playing);
    }

    public void LoadRanking()
    {
        GameSceneManager.Instance.LoadScene(SceneName.Ranking);
    }

    public void LoadMainMenuToRanking()
    {
        RankingManager.Instance.PrepareNormalRanking();

        GameSceneManager.Instance.LoadScene(SceneName.Ranking);
    }

    public void ResumeGame()
    {
        GameManager.Instance.GameResume();
    }

    public void GameExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
