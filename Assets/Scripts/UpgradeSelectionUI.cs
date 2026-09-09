using System;
using System.Collections.Generic;
using TMPro;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.UI;
public static class RarityColorTable
{
    private static readonly Dictionary<UpgradeRarity, Color> colors = new Dictionary<UpgradeRarity, Color>()
    {
        { UpgradeRarity.Common, new Color(0.6f, 0.6f, 0.6f) },      // 회색
        { UpgradeRarity.Uncommon, new Color(0.2f, 0.8f, 0.2f) },    // 초록
        { UpgradeRarity.Rare, new Color(0.2f, 0.5f, 1f) },          // 파랑
        { UpgradeRarity.Epic, new Color(0.6f, 0.2f, 0.9f) },        // 보라
        { UpgradeRarity.Legendary, new Color(1f, 0.85f, 0.2f) }     // 노랑
    };

    public static Color GetColor(UpgradeRarity rarity)
    {
        return colors.TryGetValue(rarity, out Color color) ? color : Color.white;
    }
}

public class UpgradeSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private TextMeshProUGUI[] choiceTexts;
    [SerializeField] private Image[] choiceBorders;

    private Action<UpgradeData, UpgradeRarity> onSelected;

    public void Show(List<(UpgradeData data, UpgradeRarity rarity)> choices, Action<UpgradeData, UpgradeRarity> callback)
    {

        onSelected = callback;
        panel.SetActive(true);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < choices.Count)
            {
                var (data, rarity) = choices[i];
                choiceTexts[i].text = $"[{rarity}]\n\n{data.upgradeName}\n\n{data.description}";

                if (choiceBorders != null && i < choiceBorders.Length && choiceBorders[i] != null)
                {
                    choiceBorders[i].color = RarityColorTable.GetColor(rarity);
                }

                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => Select(data, rarity));
                choiceButtons[i].gameObject.SetActive(true);
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void Select(UpgradeData data, UpgradeRarity rarity)
    {
        SoundManager.Instance.PlayClick();
        panel.SetActive(false);
        onSelected?.Invoke(data, rarity);
    }
}