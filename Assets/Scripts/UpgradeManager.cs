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
        Time.timeScale = 0f; // 일시정지

        List<UpgradeData> choices = RollUpgrades(3);
        selectionUI.Show(choices, OnUpgradeSelected);
    }

    private void OnUpgradeSelected(UpgradeData selected)
    {
        ApplyUpgrade(selected);
        Time.timeScale = 1f; // 재개
    }

    private List<UpgradeData> RollUpgrades(int count)
    {
        float luck = playerStats.GetStat(StatType.Luck);
        var weights = RarityWeightTable.GetWeights(luck);

        List<UpgradeData> result = new List<UpgradeData>();
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            UpgradeData picked = PickWeightedRandom(pool, weights);
            result.Add(picked);
            pool.Remove(picked); // 중복 방지
        }

        return result;
    }

    private UpgradeData PickWeightedRandom(List<UpgradeData> pool, Dictionary<UpgradeRarity, float> weights)
    {
        float totalWeight = pool.Sum(u => weights[u.rarity]);
        float roll = Random.Range(0f, totalWeight);

        float cumulative = 0f;
        foreach (var upgrade in pool)
        {
            cumulative += weights[upgrade.rarity];
            if (roll <= cumulative)
            {
                return upgrade;
            }
        }

        return pool[pool.Count - 1]; // 안전장치
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        switch (upgrade.upgradeType)
        {
            case UpgradeType.StatBoost:
                ApplyStatBoost(upgrade);
                break;

            case UpgradeType.WeaponLevelUp:
                weaponManager.LevelUpCurrentWeapon();
                break;
        }
    }

    private void ApplyStatBoost(UpgradeData upgrade)
    {
        if (upgrade.isPercentage)
        {
            float current = playerStats.GetStat(upgrade.targetStat);
            playerStats.AddStat(upgrade.targetStat, current * upgrade.amount);
        }
        else
        {
            playerStats.AddStat(upgrade.targetStat, upgrade.amount);
        }
    }
}