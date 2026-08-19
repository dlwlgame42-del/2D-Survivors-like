using UnityEngine;

public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 5;

    private Vector3 direction;
    private float timer;

    public void SetDirection(Vector3 dir)
    {
        direction = dir;
    }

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
        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(damage);
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    public void OnGetFromPool()
    {
        timer = lifeTime;
    }

    public void OnReleaseToPool()
    {
    }
}
