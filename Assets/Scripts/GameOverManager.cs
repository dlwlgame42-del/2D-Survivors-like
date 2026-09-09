using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI survivalTimeText;
    [SerializeField] private GameTimer gameTimer;

    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        SoundManager.Instance.PlayDefeat();

        int totalSeconds = Mathf.FloorToInt(gameTimer.ElapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        survivalTimeText.text = $"생존 시간: {minutes}:{seconds:00}";

        gameTimer.SetVisible(false);
    }

    public void OnClickRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}