using System.Collections.Generic;
using UnityEngine;

public static class RarityWeightTable
{
    private static readonly Dictionary<UpgradeRarity, float> baseWeights = new Dictionary<UpgradeRarity, float>()
    {
        { UpgradeRarity.Common, 50f },
        { UpgradeRarity.Uncommon, 30f },
        { UpgradeRarity.Rare, 15f },
        { UpgradeRarity.Epic, 4f },
        { UpgradeRarity.Legendary, 1f }
    };

    public static Dictionary<UpgradeRarity, float> GetWeights(float luck)
    {
        var result = new Dictionary<UpgradeRarity, float>();

        foreach (var pair in baseWeights)
        {
            float rarityBonus = GetLuckMultiplier(pair.Key, luck);
            result[pair.Key] = pair.Value * rarityBonus;
        }

        return result;
    }

    private static float GetLuckMultiplier(UpgradeRarity rarity, float luck)
    {
        switch (rarity)
        {
            case UpgradeRarity.Common: return Mathf.Max(1f - luck * 0.3f, 0.1f);
            case UpgradeRarity.Uncommon: return 1f;
            case UpgradeRarity.Rare: return 1f + luck * 0.5f;
            case UpgradeRarity.Epic: return 1f + luck * 1f;
            case UpgradeRarity.Legendary: return 1f + luck * 2f;
            default: return 1f;
        }
    }
}