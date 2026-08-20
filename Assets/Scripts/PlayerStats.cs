using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private Dictionary<StatType, float> stats = new Dictionary<StatType, float>()
    {
        { StatType.AttackPower, 10f },
        { StatType.MoveSpeed, 5f },
        { StatType.AttackSpeed, 1f },
        { StatType.MaxHealth, 100f },
        { StatType.Defense, 0f },
        { StatType.DodgeChance, 0f },
        { StatType.HealthRegen, 0f },
        { StatType.LifeSteal, 0f },
        { StatType.CriticalChance, 0.05f },
        { StatType.CriticalDamage, 1.5f },
        { StatType.PickupRange, 3f },
        { StatType.ExpGainRate, 1f }
    };

    public float GetStat(StatType type)
    {
        return stats.TryGetValue(type, out float value) ? value : 0f;
    }

    public void AddStat(StatType type, float amount)
    {
        stats[type] += amount;
    }

    public void MultiplyStat(StatType type, float multiplier)
    {
        stats[type] *= multiplier;
    }
}