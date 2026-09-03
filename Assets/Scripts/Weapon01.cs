using UnityEngine;

public class Weapon01 : WeaponBase
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int targetCount = 1;

    protected override void Attack()
    {
        var targets = FindNearestEnemies(targetCount);
        if (targets.Count == 0) return;

        float totalDamage = CalculateDamage() * targetCount;
        int actualShotCount = targets.Count;
        float damagePerShot = totalDamage / actualShotCount;

        foreach (var target in targets)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Quaternion rot = Quaternion.Euler(0, 0, angle);

            GameObject proj = ObjectPoolManager.Instance.Get(projectilePrefab, transform.position, rot);

            if (proj.TryGetComponent<Projectile>(out var projectile))
            {
                projectile.SetDirection(dir);
                projectile.SetDamage(damagePerShot);
            }
        }
    }
    protected override void OnLevelUp()
    {
        targetCount++;
    }

}
