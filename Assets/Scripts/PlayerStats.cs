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
        { StatType.DodgeChance, 0f },       // 회피확률
        { StatType.HealthRegen, 0f },       // 체력재생
        { StatType.LifeSteal, 0f },         // 흡혈확률
        { StatType.CriticalChance, 0.05f }, // 치명타확률
        { StatType.CriticalDamage, 1.5f },  // 치명타피해
        { StatType.PickupRange, 3f },       // 픽업범위
        { StatType.ExpGainRate, 1f },       // 경험치획득량
        { StatType.AttackRange, 10f },      // 공격범위
        { StatType.Luck, 0f }               // 행운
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