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
            Debug.Log("회피!");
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
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateSlider();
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
