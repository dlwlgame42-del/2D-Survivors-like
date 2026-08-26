using UnityEngine;

public class ProjectileEnemy : MonoBehaviour, IPoolable
{
    [SerializeField] private float lifeTime = 5f;
    private float speed;
    private float damage;
    private Vector3 direction;
    private float timer;
    private bool hasHit;

    public void SetDirection(Vector3 dir) => direction = dir;
    public void SetDamage(float value) => damage = value;

    private void Update()
    {
        transform.position += direction * 8f * Time.deltaTime;
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        if (!other.CompareTag("Player")) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            hasHit = true;
            damageable.TakeDamage(damage);
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    public void OnGetFromPool()
    {
        timer = lifeTime;
        hasHit = false;
    }

    public void OnReleaseToPool()
    {
    }
}
