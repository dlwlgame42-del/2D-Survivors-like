using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private TextMeshProUGUI[] choiceTexts;

    private Action<UpgradeData> onSelected;

    public void Show(List<UpgradeData> choices, Action<UpgradeData> callback)
    {

        onSelected = callback;
        panel.SetActive(true);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < choices.Count)
            {
                UpgradeData data = choices[i];
                choiceTexts[i].text = $"[{data.rarity}]\n\n {data.upgradeName}\n\n{data.description}";

                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => Select(data));
                choiceButtons[i].gameObject.SetActive(true);
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void Select(UpgradeData data)
    {
        panel.SetActive(false);
        onSelected?.Invoke(data);
    }
}