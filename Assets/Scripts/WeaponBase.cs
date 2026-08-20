using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("공통 스탯")]
    [SerializeField] protected float fireInterval = 1f;
    [SerializeField] protected float searchRange = 10f;
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected int damage = 5;

    [Header("강화")]
    [SerializeField] protected int weaponLevel = 1;
    protected const int MaxWeaponLevel = 5;

    protected float fireTimer;

    protected virtual void Update()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            Attack();
            fireTimer = fireInterval;
        }
    }

    protected abstract void Attack();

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
}

