using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invincibleDuration = 0.2f;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    private float currentHealth;
    private float invincibleTimer;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    private void Update()
    {
        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(float amount)
    {
        if (invincibleTimer > 0) return; 

        currentHealth -= amount;
        invincibleTimer = invincibleDuration;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("플레이어 사망");
        // 게임오버 처리, 애니메이션, UI 연결 등은 여기에 추가
    }
}
