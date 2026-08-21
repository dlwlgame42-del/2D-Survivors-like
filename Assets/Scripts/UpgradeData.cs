using UnityEngine;
public enum StatType
{
    AttackPower,
    MoveSpeed,
    AttackSpeed,
    MaxHealth,
    Defense,
    DodgeChance,
    HealthRegen,
    LifeSteal,
    CriticalChance,
    CriticalDamage,
    PickupRange,
    ExpGainRate,
    AttackRange,
    Luck
}
public enum UpgradeType
{
    StatBoost,
    WeaponLevelUp
}
public enum UpgradeRarity
{
    Common,     // 일반
    Uncommon,   // 고급
    Rare,       // 희귀
    Epic,       // 영웅
    Legendary   // 전설
}

[System.Serializable]
public class RarityValue
{
    public UpgradeRarity rarity;
    public float amount;
}

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Stat Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Header("기본 정보")]
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("업그레이드 타입")]
    public UpgradeType upgradeType;

    [Header("스탯 증가 (StatBoost)")]
    public StatType targetStat;
    public bool isPercentage;

    [Header("등급별 수치")]
    public RarityValue[] rarityValues = new RarityValue[]
    {
        new RarityValue { rarity = UpgradeRarity.Common },
        new RarityValue { rarity = UpgradeRarity.Uncommon },
        new RarityValue { rarity = UpgradeRarity.Rare },
        new RarityValue { rarity = UpgradeRarity.Epic },
        new RarityValue { rarity = UpgradeRarity.Legendary }
    };

    public float GetAmount(UpgradeRarity rarity)
    {
        foreach (var rv in rarityValues)
        {
            if (rv.rarity == rarity) return rv.amount;
        }
        return 0f;
    }
}