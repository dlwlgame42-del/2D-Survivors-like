using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    [Header("적")]
    [SerializeField] private List<EnemyTier> enemyTiers = new List<EnemyTier>();

    [Header("증가 주기")]
    [SerializeField] private float increaseInterval = 30f;

    [Header("스폰 설정")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnMargin = 1f;


    [Header("Camera")]
    [SerializeField] private Camera cam;
    [SerializeField] private GameTimer gameTimer;

    private int unlockedTierIndex = 0;
    private float increaseTimer;


    private void Start()
    {
        foreach (var tier in enemyTiers)
        {
            ObjectPoolManager.Instance.Prewarm(tier.prefab, tier.prewarmCount);
        }

        // 첫 번째 적은 시작하자마자 minCount로 활성화
        if (enemyTiers.Count > 0)
        {
            enemyTiers[0].currentCount = enemyTiers[0].minCount;
        }

        StartCoroutine(SpawnRoutine());
    }

    private void Update()
    {
        increaseTimer += Time.deltaTime;

        if (increaseTimer >= increaseInterval)
        {
            increaseTimer -= increaseInterval;
            IncreaseCurrentTier();
        }
    }

    private void IncreaseCurrentTier()
    {
        if (unlockedTierIndex >= enemyTiers.Count) return; // 모든 적이 이미 최대치

        EnemyTier current = enemyTiers[unlockedTierIndex];
        current.currentCount += current.increasePerTick;

        if (current.currentCount >= current.maxCount)
        {
            current.currentCount = current.maxCount;

            // 다음 적으로 넘어감
            unlockedTierIndex++;
            if (unlockedTierIndex < enemyTiers.Count)
            {
                enemyTiers[unlockedTierIndex].currentCount = enemyTiers[unlockedTierIndex].minCount;
                Debug.Log($"다음 적 등장: {enemyTiers[unlockedTierIndex].prefab.name}");
            }
        }

        Debug.Log($"{current.prefab.name} 마리수 증가: {current.currentCount}");
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnWave();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnWave()
    {
        // 현재 활성화된(unlockedTierIndex까지) 적들을 각자의 currentCount만큼 스폰
        for (int i = 0; i <= unlockedTierIndex && i < enemyTiers.Count; i++)
        {
            EnemyTier tier = enemyTiers[i];

            for (int j = 0; j < tier.currentCount; j++)
            {
                Vector3 spawnPos = GetRandomEdgePosition();
                ObjectPoolManager.Instance.Get(tier.prefab, spawnPos, Quaternion.identity);
            }
        }
    }

    private Vector3 GetRandomEdgePosition()
    {
        float halfy = cam.orthographicSize;
        float halfx = halfy * cam.aspect;

        Vector3 camPos = cam.transform.position;

        int edge = UnityEngine.Random.Range(0,4);
        float x, y;

        switch (edge)
        {
            case 0: // 위
                x = UnityEngine.Random.Range(camPos.x - halfx, camPos.x + halfx);
                y = camPos.y + halfy + spawnMargin;
                break;
            case 1: // 아래
                x = UnityEngine.Random.Range(camPos.x - halfx, camPos.x + halfx);
                y = camPos.y - halfy - spawnMargin;
                break;
            case 2: // 왼쪽
                x = camPos.x - halfx - spawnMargin;
                y = UnityEngine.Random.Range(camPos.y - halfy, camPos.y + halfy);
                break;
            default: // 오른쪽
                x = camPos.x + halfx + spawnMargin;
                y = UnityEngine.Random.Range(camPos.y - halfy, camPos.y + halfy);
                break;
        }

        return new Vector3(x, y, 0);
    }
}
