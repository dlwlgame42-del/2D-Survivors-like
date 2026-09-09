using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private LayerMask expOrbLayer;
    [SerializeField] private UpgradeManager upgradeManager;

    private int currentExp;
    private int currentLevel = 1;
    [SerializeField] private int expToNextLevel = 10;

    public int CurrentExp => currentExp;
    public int ExpToNextLevel => expToNextLevel;
    public int CurrentLevel => currentLevel;
    public float ExpRatio => (float)currentExp / expToNextLevel;

    private void Update()
    {
        DetectNearbyOrbs();
    }

    private void DetectNearbyOrbs()
    {
        float pickupRange = playerStats.GetStat(StatType.PickupRange);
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
        float expGainRate = playerStats.GetStat(StatType.ExpGainRate);
        int finalExp = Mathf.RoundToInt(amount * expGainRate);

        currentExp += finalExp;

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

        SoundManager.Instance.PlayLevelUp();
        upgradeManager.ShowUpgradeSelection();
    }
}
