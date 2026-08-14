using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemySpawnData
    {
        public GameObject prefab;
        public int spawnCount = 1;
        public int prewarmCount = 10;
    }

    [Header("Enemy Setting")]
    [SerializeField] 
    private List<EnemySpawnData> enemyTypes = new List<EnemySpawnData>();

    [Header("Spawn Setting")]
    [SerializeField] 
    private float spawnInterval = 3f;
    [SerializeField] 
    private float spawnMargin = 1f;

    [Header("Camera")]
    [SerializeField] 
    private Camera cam;

    private void Start()
    {
        foreach (var data in enemyTypes)
        {
            ObjectPoolManager.Instance.Prewarm(data.prefab, data.prewarmCount);
        }

        StartCoroutine(SpawnRoutine());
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
        foreach (var data in enemyTypes)
        {
            for (int i = 0; i < data.spawnCount; i++)
            {
                Vector3 spawnPos = GetRandomEdgePosition();
                ObjectPoolManager.Instance.Get(data.prefab, spawnPos, Quaternion.identity);
            }
        }
    }
    private Vector3 GetRandomEdgePosition()
    {
        float halfy = cam.orthographicSize;
        float halfx = halfy * cam.aspect;

        Vector3 camPos = cam.transform.position;

        int edge = Random.Range(0,4);
        float x, y;

        switch (edge)
        {
            case 0: // 위
                x = Random.Range(camPos.x - halfx, camPos.x + halfx);
                y = camPos.y + halfy + spawnMargin;
                break;
            case 1: // 아래
                x = Random.Range(camPos.x - halfx, camPos.x + halfx);
                y = camPos.y - halfy - spawnMargin;
                break;
            case 2: // 왼쪽
                x = camPos.x - halfx - spawnMargin;
                y = Random.Range(camPos.y - halfy, camPos.y + halfy);
                break;
            default: // 오른쪽
                x = camPos.x + halfx + spawnMargin;
                y = Random.Range(camPos.y - halfy, camPos.y + halfy);
                break;
        }

        return new Vector3(x, y, 0);
    }
}
