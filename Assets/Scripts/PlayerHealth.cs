using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private float invincibleDuration = 0.2f;
    [SerializeField] private GameOverManager gameOverManager;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    [Header("피격 효과")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float hitFlashDuration = 0.15f;

    [Header("플로팅 텍스트")]
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private Vector3 healOffset = new Vector3(0.5f, 0.5f, 0);
    [SerializeField] private Vector3 dodgeOffset = new Vector3(-0.5f, 0.5f, 0);

    private float currentHealth;
    private float invincibleTimer;
    private float regenTimer;
    private bool isDead;
    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        currentHealth = playerStats.GetStat(StatType.MaxHealth);
        UpdateSlider();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (floatingTextPrefab != null)
        {
            ObjectPoolManager.Instance.Prewarm(floatingTextPrefab, 10);
        }
    }

    private void Update()
    {
        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
        }

        HandleRegen();
    }

    private void HandleRegen()
    {
        if (isDead) return;

        float regenPerSecond = playerStats.GetStat(StatType.HealthRegen);
        if (regenPerSecond <= 0) return;

        regenTimer += Time.deltaTime;
        if (regenTimer >= 1f)
        {
            regenTimer -= 1f;
            Heal(regenPerSecond);
        }
    }
    public void TakeDamage(float amount)
    {
        if (isDead || invincibleTimer > 0) return;

        float dodgeChance = playerStats.GetStat(StatType.DodgeChance);
        if (Random.value < dodgeChance)
        {
            ShowFloatingText("회피", Color.cyan, dodgeOffset);
            return;
        }

        float defense = playerStats.GetStat(StatType.Defense);
        float finalDamage = Mathf.Max(amount - defense, 1f);

        currentHealth -= finalDamage;
        invincibleTimer = invincibleDuration;

        UpdateSlider();
        PlayHitFlash();

        if (currentHealth <= 0)
        {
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
        spriteRenderer.color = hitColor;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        float maxHealth = playerStats.GetStat(StatType.MaxHealth);
        float before = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateSlider();

        float actualHealed = currentHealth - before;
        if (actualHealed > 0)
        {
            ShowFloatingText($"+{actualHealed:0}", Color.green, healOffset);
        }
    }

    private void ShowFloatingText(string text, Color color, Vector3 offset)
    {
        if (floatingTextPrefab == null) return;

        Vector3 spawnPos = transform.position + offset;

        GameObject textObj = ObjectPoolManager.Instance.Get(floatingTextPrefab, spawnPos, Quaternion.identity);

        if (textObj.TryGetComponent<FloatingText>(out var floatingText))
        {
            floatingText.Setup(text, color);
        }
    }

    private void UpdateSlider()
    {
        if (healthSlider == null) return;
        healthSlider.maxValue = playerStats.GetStat(StatType.MaxHealth);
        healthSlider.value = currentHealth;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        gameOverManager.ShowGameOver();
    }
}
