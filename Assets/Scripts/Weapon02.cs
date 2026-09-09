using UnityEngine;

public class Weapon02 : WeaponBase
{
    [SerializeField] private float coneAngle = 90f;
    [SerializeField] private float coneAngleIncreasePerLevel = 30f;
    [SerializeField] private SwingVisual swingVisual;

    private int assumedTargetCount = 1;
    private float lastAppliedRange = -1f;

    protected override void Update()
    {
        base.Update();
        UpdateBarLengthIfNeeded();
    }

    private void UpdateBarLengthIfNeeded()
    {
        if (Mathf.Approximately(searchRange, lastAppliedRange)) return;

        swingVisual?.SetBarLength(searchRange);
        lastAppliedRange = searchRange;
    }

    protected override void Attack()
    {
        var nearest = FindNearestEnemies(1);
        if (nearest.Count == 0) return;

        Vector2 dir = (nearest[0].position - transform.position).normalized;
        Collider2D[] enemies = FindEnemiesInRange(coneAngle, dir);

        swingVisual?.PlaySwing(dir);
        PlayAttackSound();

        if (enemies.Length == 0) return;

        float baseDamagePerHit = CalculateBaseDamage();
        float totalBaseDamage = baseDamagePerHit * assumedTargetCount;
        float compressedBaseDamage = totalBaseDamage / enemies.Length;

        foreach (var enemyCollider in enemies)
        {
            if (enemyCollider.TryGetComponent<IDamageable>(out var damageable))
            {
                float finalDamage = ApplyCritical(compressedBaseDamage, out bool isCrit);
                DealSplitDamage(damageable, finalDamage);
                ShowDamageText(enemyCollider.transform.position, finalDamage, isCrit);
            }
        }
    }

    private void DealSplitDamage(IDamageable target, float damage)
    {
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

    protected override void OnLevelUp()
    {
        coneAngle += coneAngleIncreasePerLevel;
        assumedTargetCount++;
        swingVisual?.SetSwingRange(coneAngle);
    }
}