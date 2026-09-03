using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected PlayerStats playerStats;
    [SerializeField] protected float baseFireInterval = 1f;
    [SerializeField] protected float searchRange = 10f;
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected int baseDamage = 5;

    [Header("강화")]
    [SerializeField] protected int weaponLevel = 1;
    protected const int MaxWeaponLevel = 5;

    protected float fireTimer;

    protected virtual void Update()
    {
        float attackSpeed = playerStats.GetStat(StatType.AttackSpeed);
        float actualInterval = baseFireInterval / Mathf.Max(attackSpeed, 0.01f);

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            Attack();
            fireTimer = actualInterval;
        }
    }

    protected abstract void Attack();

    protected float CalculateBaseDamage()
    {
        float attackPower = playerStats.GetStat(StatType.AttackPower);
        return baseDamage + attackPower;
    }

    protected float ApplyCritical(float damage)
    {
        float critChance = playerStats.GetStat(StatType.CriticalChance);
        if (Random.value < critChance)
        {
            float critMultiplier = playerStats.GetStat(StatType.CriticalDamage);
            damage *= critMultiplier;
        }
        return damage;
    }

    protected float CalculateDamage()
    {
        return ApplyCritical(CalculateBaseDamage());
    }

    protected void DealDamage(IDamageable target)
    {
        float damage = CalculateDamage();
        target.TakeDamage(damage);

        float lifeSteal = playerStats.GetStat(StatType.LifeSteal);
        if (Random.value < lifeSteal)
        {
            if (playerStats.TryGetComponent<PlayerHealth>(out var health))
            {
                health.Heal(1f);
            }
        }
    }

    public void LevelUp()
    {
        if (weaponLevel >= MaxWeaponLevel) return;
        weaponLevel++;
        OnLevelUp();
    }

    protected abstract void OnLevelUp();
    public int GetLevel() => weaponLevel;

    protected Collider2D[] FindEnemiesInRange(float coneAngle = 360f, Vector2? facingDir = null)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRange, enemyLayer);

        if (coneAngle >= 360f)
        {
            return hits;
        }

        Vector2 dir = facingDir ?? transform.right;
        var filtered = new List<Collider2D>();

        foreach (var hit in hits)
        {
            Vector2 dirToEnemy = (hit.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(dir, dirToEnemy);

            if (angle <= coneAngle / 2f)
            {
                filtered.Add(hit);
            }
        }

        return filtered.ToArray();
    }

    protected List<Transform> FindNearestEnemies(int count)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRange, enemyLayer);

        var sorted = new List<Collider2D>(hits);
        sorted.Sort((a, b) =>
        {
            float distA = Vector2.Distance(transform.position, a.transform.position);
            float distB = Vector2.Distance(transform.position, b.transform.position);
            return distA.CompareTo(distB);
        });

        var result = new List<Transform>();
        int takeCount = Mathf.Min(count, sorted.Count);

        for (int i = 0; i < takeCount; i++)
        {
            result.Add(sorted[i].transform);
        }

        return result;
    }

    public void SetPlayerStats(PlayerStats stats)
    {
        playerStats = stats;
    }
}

