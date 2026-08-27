using UnityEngine;

public class Weapon02 : WeaponBase
{
    [SerializeField] private float coneAngle = 90f;
    [SerializeField] private float coneAngleIncreasePerLevel = 30f;
    [SerializeField] private SwingVisual swingVisual;

    private void Start()
    {
        swingVisual?.SetBarLength(searchRange);
    }

    protected override void Attack()
    {
        var nearest = FindNearestEnemies(1);
        if (nearest.Count == 0) return;

        Vector2 dir = (nearest[0].position - transform.position).normalized;
        Collider2D[] enemies = FindEnemiesInRange(coneAngle, dir);

        swingVisual?.PlaySwing(dir);

        if (enemies.Length == 0) return;

        float damagePerTarget = CalculateDamage() / enemies.Length;

        foreach (var enemyCollider in enemies)
        {
            if (enemyCollider.TryGetComponent<IDamageable>(out var damageable))
            {
                DealSplitDamage(damageable, damagePerTarget);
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
        swingVisual?.SetSwingRange(coneAngle);
    }
}