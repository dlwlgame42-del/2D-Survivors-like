using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected PlayerStats playerStats;
    [SerializeField] protected float baseFireInterval = 1f;
    [SerializeField] protected float searchRange = 10f;
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected int baseDamage = 5;

    [Header("공격 사운드")]
    [SerializeField] protected AudioClip attackSound;
    private AudioSource audioSource;

    [Header("강화")]
    [SerializeField] protected int weaponLevel = 1;
    protected const int MaxWeaponLevel = 5;

    [Header("데미지 텍스트")]
    [SerializeField] protected GameObject damageTextPrefab;

    protected float fireTimer;

    public virtual void InitializeStats()
    {
        playerStats.SetStat(StatType.AttackRange, searchRange);
    }

    protected virtual void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    protected void PlayAttackSound()
    {
        if (attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }

    protected virtual void Update()
    {
        searchRange = playerStats.GetStat(StatType.AttackRange);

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

    protected float ApplyCritical(float damage, out bool isCritical)
    {
        float critChance = playerStats.GetStat(StatType.CriticalChance);
        isCritical = Random.value < critChance;

        if (isCritical)
        {
            float critMultiplier = playerStats.GetStat(StatType.CriticalDamage);
            damage *= critMultiplier;
        }

        return damage;
    }

    protected float CalculateDamage()
    {
        return ApplyCritical(CalculateBaseDamage(), out _);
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

    protected void ShowDamageText(Vector3 worldPos, float damage, bool isCritical)
    {
        if (damageTextPrefab == null) return;

        Vector3 spawnPos = worldPos + new Vector3(0, 0.5f, 0);
        GameObject textObj = ObjectPoolManager.Instance.Get(damageTextPrefab, spawnPos, Quaternion.identity);

        if (textObj.TryGetComponent<FloatingText>(out var floatingText))
        {
            string text = Mathf.RoundToInt(damage).ToString();
            Color color = isCritical ? Color.yellow : Color.white;
            floatingText.Setup(text, color, isCritical);
        }
    }

    public void SetPlayerStats(PlayerStats stats)
    {
        playerStats = stats;
    }
}

