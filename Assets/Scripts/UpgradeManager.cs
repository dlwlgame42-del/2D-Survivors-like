using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private WeaponManager weaponManager;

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