using System;
using UnityEngine;

public class Boss01 : EnemyBase
{
    public static event Action OnBossDefeated;

    [Header("보스 체력바")]
    [SerializeField] private GameObject healthBarPrefab;
    private BossHealthBar healthBarInstance;

    protected override void Awake()
    {
        base.Awake();
        SpawnHealthBar();
    }

    private void SpawnHealthBar()
    {
        if (healthBarPrefab == null) return;

        GameObject barObj = Instantiate(healthBarPrefab);
        healthBarInstance = barObj.GetComponent<BossHealthBar>();
        healthBarInstance.Initialize(transform, maxHealth);
    }

    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);
        healthBarInstance?.UpdateHealth(currentHealth);
    }

    protected override void Die()
    {
        OnBossDefeated?.Invoke();
        base.Die();
    }
}
