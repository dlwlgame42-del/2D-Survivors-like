using System;
using UnityEngine;

[Serializable]
public class EnemyTier
{
    public GameObject prefab;
    public int minCount = 3;
    public int increasePerTick = 1;
    public int maxCount = 10;
    public int prewarmCount = 15;

    [HideInInspector] public int currentCount;
}