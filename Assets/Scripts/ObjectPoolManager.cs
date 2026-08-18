using System.Collections.Generic;
using UnityEngine;
public interface IPoolable
{
    void OnGetFromPool();
    void OnReleaseToPool();
}

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    private Dictionary<GameObject, Queue<GameObject>> poolDict = new Dictionary<GameObject, Queue<GameObject>>();
    private Dictionary<GameObject, GameObject> spawnedToPrefab = new Dictionary<GameObject, GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    // 미리 채워두는 함수
    public void Prewarm(GameObject prefab, int count)
    {
        if (!poolDict.ContainsKey(prefab))
        {
            poolDict[prefab] = new Queue<GameObject>();
        }

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            poolDict[prefab].Enqueue(obj);
        }
    }

    // 활성화
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!poolDict.ContainsKey(prefab))
        {
            poolDict[prefab] = new Queue<GameObject>();
        }

        GameObject obj;
        if (poolDict[prefab].Count > 0)
        {
            obj = poolDict[prefab].Dequeue();
        }
        else
        {
            obj = Instantiate(prefab);
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        spawnedToPrefab[obj] = prefab;

        if (obj.TryGetComponent<IPoolable>(out var poolable))
        {
            poolable.OnGetFromPool();
        }

        return obj;
    }

    public void Release(GameObject obj)
    {
        obj.SetActive(false);

        if (obj.TryGetComponent<IPoolable>(out var poolable))
        {
            poolable.OnReleaseToPool();
        }

        if (spawnedToPrefab.TryGetValue(obj, out GameObject prefab))
        {
            poolDict[prefab].Enqueue(obj);
        }
        else
        {
            Debug.LogWarning($"{obj.name}은 풀에서 생성된 오브젝트가 아닙니다.");
        }
    }
}
