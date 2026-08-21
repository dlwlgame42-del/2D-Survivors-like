using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private List<UpgradeData> allUpgrades;
    [SerializeField] private UpgradeSelectionUI selectionUI;

    public void ShowUpgradeSelection()
    {
        Time.timeScale = 0f;
        var choices = RollUpgrades(3);
        selectionUI.Show(choices, OnUpgradeSelected);
    }

    private void OnUpgradeSelected(UpgradeData data, UpgradeRarity rarity)
    {
        ApplyUpgrade(data, rarity);
        Time.timeScale = 1f;
    }

    private List<(UpgradeData data, UpgradeRarity rarity)> RollUpgrades(int count)
    {
        float luck = playerStats.GetStat(StatType.Luck);
        var weights = RarityWeightTable.GetWeights(luck);

        var result = new List<(UpgradeData, UpgradeRarity)>();
        var pool = new List<UpgradeData>(allUpgrades);

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            UpgradeData picked = pool[Random.Range(0, pool.Count)];
            UpgradeRarity rolledRarity = RollRarity(weights);

            result.Add((picked, rolledRarity));
            pool.Remove(picked);
        }

        return result;
    }

    private UpgradeRarity RollRarity(Dictionary<UpgradeRarity, float> weights)
    {
        float totalWeight = weights.Values.Sum();
        float roll = Random.Range(0f, totalWeight);

        float cumulative = 0f;
        foreach (var pair in weights)
        {
            cumulative += pair.Value;
            if (roll <= cumulative) return pair.Key;
        }

        return UpgradeRarity.Common;
    }

    public void ApplyUpgrade(UpgradeData upgrade, UpgradeRarity rarity)
    {
        switch (upgrade.upgradeType)
        {
            case UpgradeType.StatBoost:
                ApplyStatBoost(upgrade, rarity);
                break;

            case UpgradeType.WeaponLevelUp:
                weaponManager.LevelUpCurrentWeapon();
                break;
        }
    }

    private void ApplyStatBoost(UpgradeData upgrade, UpgradeRarity rarity)
    {
        float amount = upgrade.GetAmount(rarity);

        if (upgrade.isPercentage)
        {
            float current = playerStats.GetStat(upgrade.targetStat);
            playerStats.AddStat(upgrade.targetStat, current * amount);
        }
        else
        {
            playerStats.AddStat(upgrade.targetStat, amount);
        }
    }
}