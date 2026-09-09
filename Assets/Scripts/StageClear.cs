using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StageClearManager : MonoBehaviour
{
    [SerializeField] private GameObject clearPanel;
    [SerializeField] private TextMeshProUGUI clearTimeText;
    [SerializeField] private GameTimer gameTimer;

    private void OnEnable()
    {
        Boss01.OnBossDefeated += ShowStageClear;
    }

    private void OnDisable()
    {
        Boss01.OnBossDefeated -= ShowStageClear;
    }

    private void ShowStageClear()
    {
        Time.timeScale = 0f;
        clearPanel.SetActive(true);
        SoundManager.Instance.PlayVictory();

        int totalSeconds = Mathf.FloorToInt(gameTimer.ElapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        clearTimeText.text = $"클리어 시간: {minutes}:{seconds:00}";

        gameTimer.SetVisible(false);
    }

    public void OnClickNextStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void OnClickRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}