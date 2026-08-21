using UnityEngine;

public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;

    private float damage;
    private Vector3 direction;
    private float timer;
    private bool hasHit;

    public void SetDirection(Vector3 dir) => direction = dir;
    public void SetDamage(float value) => damage = value;

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;
        if (hasHit) return;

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
