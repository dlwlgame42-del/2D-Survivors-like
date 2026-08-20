using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private float invincibleDuration = 0.2f;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    private float currentHealth;
    private float invincibleTimer;
    private float regenTimer;

    private void Awake()
    {
        currentHealth = playerStats.GetStat(StatType.MaxHealth);
        UpdateSlider();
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
        float regenPerSecond = playerStats.GetStat(StatType.HealthRegen);
        if (regenPerSecond <= 0) return;

        regenTimer += Time.deltaTime;
        if (regenTimer >= 1f) // 1초마다 재생량만큼 회복
        {
            regenTimer -= 1f;
            Heal(regenPerSecond);
        }
    }
    public void TakeDamage(float amount)
    {
        if (invincibleTimer > 0) return;

        // 회피
        float dodgeChance = playerStats.GetStat(StatType.DodgeChance);
        if (Random.value < dodgeChance)
        {
            Debug.Log("회피!");
            return;
        }

        // 방어력
        float defense = playerStats.GetStat(StatType.Defense);
        float finalDamage = Mathf.Max(amount - defense, 1f);

        currentHealth -= amount;
        invincibleTimer = invincibleDuration;

        UpdateSlider();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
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
        Debug.Log("플레이어 사망");
        // 게임오버 처리, 애니메이션, UI 연결 등은 여기에 추가
    }
}
