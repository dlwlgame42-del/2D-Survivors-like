using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpBarUI : MonoBehaviour
{
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private Slider expSlider;
    [SerializeField] private TextMeshProUGUI levelText;

    private void Update()
    {
        expSlider.value = playerExperience.ExpRatio;
        levelText.text = $"Lv. {playerExperience.CurrentLevel:00}";
    }
}