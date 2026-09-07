using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private Dictionary<StatType, float> stats = new Dictionary<StatType, float>()
    {
        { StatType.AttackPower, 10f },      // 공격력
        { StatType.MoveSpeed, 5f },         // 이동속도
        { StatType.AttackSpeed, 1f },       // 공격속도
        { StatType.MaxHealth, 100f },       // 최대체력
        { StatType.Defense, 0f },           // 방어력
        { StatType.DodgeChance, 0.01f },    // 회피확률
        { StatType.HealthRegen, 0f },       // 체력재생
        { StatType.LifeSteal, 0.01f },      // 흡혈확률
        { StatType.CriticalChance, 0.05f }, // 치명타확률
        { StatType.CriticalDamage, 1.5f },  // 치명타피해
        { StatType.PickupRange, 3f },       // 픽업범위
        { StatType.ExpGainRate, 1f },       // 경험치획득량
        { StatType.AttackRange, 10f },      // 공격범위
        { StatType.Luck, 0f }               // 행운
    };

    private static readonly Dictionary<StatType, float> statCaps = new Dictionary<StatType, float>()
    {
        { StatType.DodgeChance, 0.7f },      // 회피 70%
        { StatType.LifeSteal, 0.5f },        // 흡혈 50%
        { StatType.CriticalChance, 0.8f },   // 치명타확률 80%
        { StatType.Luck, 2f },               // 행운 200%
        { StatType.AttackRange, 40f },       // 공격범위 400%
        { StatType.PickupRange, 12f }        // 픽업범위 400%
    };

    public float GetStat(StatType type)
    {
        return stats.TryGetValue(type, out float value) ? value : 0f;
    }

    public void AddStat(StatType type, float amount)
    {
        stats[type] += amount;
        ClampStat(type);
    }

    public void MultiplyStat(StatType type, float multiplier)
    {
        stats[type] *= multiplier;
        ClampStat(type);
    }

    private void ClampStat(StatType type)
    {
        if (statCaps.TryGetValue(type, out float cap))
        {
            stats[type] = Mathf.Min(stats[type], cap);
        }
    }

    public bool IsStatCapped(StatType type)
    {
        if (statCaps.TryGetValue(type, out float cap))
        {
            return stats[type] >= cap;
        }
        return false;
    }
    public void SetStat(StatType type, float value)
    {
        stats[type] = value;
        ClampStat(type);
    }
}