using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public abstract class EnemyBase : MonoBehaviour, IPoolable, IDamageable
{
    [Header("공통 스탯")]
    [SerializeField] protected float maxHealth = 10f;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected int contactDamage = 1;

    [Header("경험치")]
    [SerializeField] protected GameObject expOrbPrefab;
    [SerializeField] protected int expAmount = 1;

    [Header("비주얼 애니메이션")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected float bobSpeed = 8f;
    [SerializeField] protected float bobAmount = 0.1f;
    [SerializeField] protected float tiltAmount = 5f;

    [Header("피격 효과")]
    [SerializeField] protected Color hitFlashColor = Color.red;
    [SerializeField] protected float hitFlashDuration = 0.1f;

    private Vector3 baseLocalPos;
    private float bobTimer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    protected float currentHealth;
    protected Transform target;

    protected float hitInvincibleDuration = 0.05f;
    protected bool isDead;
    private float hitInvincibleTimer;

    protected virtual void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (spriteRenderer != null)
        {
            baseLocalPos = spriteRenderer.transform.localPosition;
            originalColor = spriteRenderer.color;
        }
    }

    protected virtual void Update()
    {
        UpdateHitInvincibility();
        Move();
    }
    protected void UpdateHitInvincibility()
    {
        if (hitInvincibleTimer > 0)
        {
            hitInvincibleTimer -= Time.deltaTime;
        }
    }

    protected virtual void Move()
    {
        if (target == null) return;

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        UpdateVisual(dir);
    }

    protected void UpdateVisual(Vector3 moveDir)
    {
        if (spriteRenderer == null) return;

        if (Mathf.Abs(moveDir.x) > 0.01f)
        {
            spriteRenderer.flipX = moveDir.x > 0;
        }

        bobTimer += Time.deltaTime * bobSpeed;

        float bobOffset = Mathf.Sin(bobTimer) * bobAmount;
        float tilt = Mathf.Sin(bobTimer) * tiltAmount;

        spriteRenderer.transform.localPosition = baseLocalPos + new Vector3(0, bobOffset, 0);
        spriteRenderer.transform.localRotation = Quaternion.Euler(0, 0, tilt);
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead || hitInvincibleTimer > 0) return;

        hitInvincibleTimer = hitInvincibleDuration;

        currentHealth -= amount;
        PlayHitFlash();

        if (currentHealth <= 0)
        {
            isDead = true;
            Die();
        }
    }

    private void PlayHitFlash()
    {
        if (spriteRenderer == null) return;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
    }

    protected virtual void Die()
    {
        SpawnExpOrb();
        ObjectPoolManager.Instance.Release(gameObject);
    }

    protected virtual void SpawnExpOrb()
    {
        if (expOrbPrefab == null) return;

        Vector3 spawnPos = GetClampedPosition(transform.position);
        GameObject orb = ObjectPoolManager.Instance.Get(expOrbPrefab, spawnPos, Quaternion.identity);

        if (orb.TryGetComponent<ExpOrb>(out var expOrb))
        {
            expOrb.SetAmount(expAmount);
        }
    }

    private Vector3 GetClampedPosition(Vector3 pos)
    {
        StageData stageData = StageManager.Instance.CurrentStageData;
        float margin = 2f;

        float x = Mathf.Clamp(pos.x, stageData.LimitMin.x + margin, stageData.LimitMax.x - margin);
        float y = Mathf.Clamp(pos.y, stageData.LimitMin.y + margin, stageData.LimitMax.y - margin);

        return new Vector3(x, y, pos.z);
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
        isDead = false;
        hitInvincibleTimer = 0f;

        if (spriteRenderer != null && flashCoroutine == null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public virtual void OnReleaseToPool()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
    }
}
