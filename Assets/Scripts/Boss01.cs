using System;
using UnityEngine;

public class Boss01 : EnemyBase
{
    public static event Action OnBossDefeated;

    protected override void Die()
    {
        OnBossDefeated?.Invoke();
        base.Die();
    }
}
