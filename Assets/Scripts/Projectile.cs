using UnityEngine;

public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private GameObject damageTextPrefab;

    private float damage;
    private bool isCritical;
    private Vector3 direction;
    private float timer;
    private bool hasHit;

    public void SetDirection(Vector3 dir) => direction = dir;
    public void SetDamage(float value, bool critical = false)
    {
        damage = value;
        isCritical = critical;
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
        if (other.CompareTag("Player")) return;
        if (hasHit) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            hasHit = true;
            damageable.TakeDamage(damage);
            ShowDamageText(other.transform.position);
            ObjectPoolManager.Instance.Release(gameObject);
        }
    }

    private void ShowDamageText(Vector3 pos)
    {
        if (damageTextPrefab == null) return;

        Vector3 spawnPos = pos + new Vector3(0, 0.5f, 0);
        GameObject textObj = ObjectPoolManager.Instance.Get(damageTextPrefab, spawnPos, Quaternion.identity);

        if (textObj.TryGetComponent<FloatingText>(out var floatingText))
        {
            string text = Mathf.RoundToInt(damage).ToString();
            Color color = isCritical ? Color.yellow : Color.white;
            floatingText.Setup(text, color, isCritical);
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
