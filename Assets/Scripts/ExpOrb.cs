using UnityEngine;

public class ExpOrb : MonoBehaviour, IPoolable
{
    [SerializeField] private float moveSpeed = 8f;

    private int amount;
    private Transform target;
    private bool isAttracted;

    public void SetAmount(int value)
    {
        amount = value;
    }

    public void Attract(Transform playerTransform)
    {
        target = playerTransform;
        isAttracted = true;
    }

    private void Update()
    {
        if (!isAttracted || target == null) return;

        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerExperience>(out var playerExp))
        {
            playerExp.AddExp(amount);
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    public void OnGetFromPool()
    {
        isAttracted = false;
        target = null;
    }

    public void OnReleaseToPool()
    {
    }
}
