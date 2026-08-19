using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [SerializeField] private float pickupRange = 3f; 
    [SerializeField] private LayerMask expOrbLayer;

    private int currentExp;
    private int currentLevel = 1;
    [SerializeField] private int expToNextLevel = 10;

    private void Update()
    {
        DetectNearbyOrbs();
    }

    private void DetectNearbyOrbs()
    {
        Collider2D[] orbs = Physics2D.OverlapCircleAll(transform.position, pickupRange, expOrbLayer);

        foreach (var orbCollider in orbs)
        {
            float dist = Vector2.Distance(transform.position, orbCollider.transform.position);
            if (dist > pickupRange) continue;

            if (orbCollider.TryGetComponent<ExpOrb>(out var orb))
            {
                orb.Attract(transform);
            }
        }
    }

    public void AddExp(int amount)
    {
        currentExp += amount;

        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentExp -= expToNextLevel;
        currentLevel++;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.2f); 

        Debug.Log($"레벨업! 현재 레벨: {currentLevel}");
    }

    public void IncreasePickupRange(float amount)
    {
        pickupRange += amount;
    }
}
