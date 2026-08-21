using UnityEngine;

public class Weapon01 : WeaponBase
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int targetCount = 1;

    protected override void Attack()
    {
        var targets = FindNearestEnemies(targetCount);
        Debug.Log($"발사 대상 수: {targets.Count} (targetCount: {targetCount})");

        foreach (var target in targets)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Quaternion rot = Quaternion.Euler(0, 0, angle);

            GameObject proj = ObjectPoolManager.Instance.Get(projectilePrefab, transform.position, rot);

            if (proj.TryGetComponent<Projectile>(out var projectile))
            {
                projectile.SetDirection(dir);
                projectile.SetDamage(CalculateDamage());
            }
        }
    }
    protected override void OnLevelUp()
    {
        targetCount++;
        Debug.Log($"targetCount 증가: {targetCount}");
    }

}
