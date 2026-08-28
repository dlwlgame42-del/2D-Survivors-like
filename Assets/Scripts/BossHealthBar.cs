using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Vector3 offset = new Vector3(0, 1.5f, 0);

    private Transform bossTransform;

    public void Initialize(Transform boss, float maxHealth)
    {
        bossTransform = boss;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;
    }

    public void UpdateHealth(float currentHealth)
    {
        healthSlider.value = currentHealth;
    }

    private void LateUpdate()
    {
        if (bossTransform == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = bossTransform.position + offset;
    }
}