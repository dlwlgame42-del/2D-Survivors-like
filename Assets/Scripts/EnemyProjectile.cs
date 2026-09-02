using UnityEngine;

public class EnemyProjectile : EnemyBase
{
    [Header("원거리 몬스터 설정")]
    [SerializeField] private float preferredDistance = 5f;
    [SerializeField] private float distanceTolerance = 0.5f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private float projectileDamage = 5f;

    private float attackTimer;

    protected override void Update()
    {
        base.Update();
        HandleAttack();
    }

    protected override void Move()
    {
        if (target == null) return;

        float dist = Vector3.Distance(transform.position, target.position);
        Vector3 dir = (target.position - transform.position).normalized;

        if (dist > preferredDistance + distanceTolerance)
        {
            transform.position += dir * moveSpeed * Time.deltaTime;
        }
        else if (dist < preferredDistance - distanceTolerance)
        {
            transform.position -= dir * moveSpeed * Time.deltaTime;
        }

        UpdateVisual(dir);
    }

    private void HandleAttack()
    {
        if (target == null) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0)
        {
            FireProjectile();
            attackTimer = attackCooldown;
        }
    }

    private void FireProjectile()
    {
        Vector3 dir = (target.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Quaternion rot = Quaternion.Euler(0, 0, angle);

        GameObject proj = ObjectPoolManager.Instance.Get(projectilePrefab, transform.position, rot);

        if (proj.TryGetComponent<ProjectileEnemy>(out var behavior))
        {
            behavior.SetDirection(dir);
            behavior.SetDamage(projectileDamage);
        }
    }
}