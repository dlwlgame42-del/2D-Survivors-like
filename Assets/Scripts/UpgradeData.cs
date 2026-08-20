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
[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Stat Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Header("기본 정보")]
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("등급")]
    public UpgradeRarity rarity;

    [Header("업그레이드 타입")]
    public UpgradeType upgradeType;

    [Header("스탯 증가 (StatBoost)")]
    public StatType targetStat;
    public float amount;
    public bool isPercentage;

}