using Unity.VisualScripting;
using UnityEngine;

public abstract class EnemyBase : MonoBehaviour, IPoolable, IDamageable
{
    [Header("공통 스탯")]
    [SerializeField] protected float maxHealth = 10f;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected int contactDamage = 1;

    [Header("경험치")]
    [SerializeField] protected GameObject expOrbPrefab;
    [SerializeField] protected int expAmount = 1;

    protected float currentHealth;
    protected Transform target;

    protected virtual void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    protected virtual void Update()
    {
        Move();
    }

    protected virtual void Move()
    {
        if (target == null) return;

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
    }

    public virtual void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        SpawnExpOrb();
        ObjectPoolManager.Instance.Release(gameObject);
    }

    protected virtual void SpawnExpOrb()
    {
        if (expOrbPrefab == null) return;

        GameObject orb = ObjectPoolManager.Instance.Get(expOrbPrefab, transform.position, Quaternion.identity);

        if (orb.TryGetComponent<ExpOrb>(out var expOrb))
        {
            expOrb.SetAmount(expAmount);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(contactDamage);
        }
    }

    public virtual void OnGetFromPool()
    {
        currentHealth = maxHealth;
    }

    public virtual void OnReleaseToPool()
    {
        // 상태 초기화
    }
}
