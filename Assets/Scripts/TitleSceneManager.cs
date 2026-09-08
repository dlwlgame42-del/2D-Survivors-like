using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pressAnyKeyText;
    [SerializeField] private float blinkInterval = 0.6f;
    [SerializeField] private string gameSceneName = "Stage1";

    private float blinkTimer;
    private bool isVisible = true;

    private void Update()
    {
        HandleBlink();
        CheckAnyKeyPressed();
    }

    private void HandleBlink()
    {
        blinkTimer += Time.deltaTime;

        if (blinkTimer >= blinkInterval)
        {
            blinkTimer -= blinkInterval;
            isVisible = !isVisible;

            Color c = pressAnyKeyText.color;
            c.a = isVisible ? 1f : 0f;
            pressAnyKeyText.color = c;
        }
    }

    private void CheckAnyKeyPressed()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            GoToGameScene();
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            GoToGameScene();
        }
    }

    private void GoToGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}