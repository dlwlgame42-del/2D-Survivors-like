using System;
using System.Collections.Generic;
using TMPro;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private TextMeshProUGUI[] choiceTexts;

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
        panel.SetActive(false);
        onSelected?.Invoke(data, rarity);
    }
}