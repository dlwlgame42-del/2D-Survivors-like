using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StatPanelUI : MonoBehaviour
{
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private WeaponManager weaponManager;

    [Header("텍스트 연결")]
    [SerializeField] private TextMeshProUGUI weaponLevelText;
    [SerializeField] private TextMeshProUGUI attackPowerText;
    [SerializeField] private TextMeshProUGUI moveSpeedText;
    [SerializeField] private TextMeshProUGUI attackSpeedText;
    [SerializeField] private TextMeshProUGUI maxHealthText;
    [SerializeField] private TextMeshProUGUI defenseText;
    [SerializeField] private TextMeshProUGUI dodgeChanceText;
    [SerializeField] private TextMeshProUGUI healthRegenText;
    [SerializeField] private TextMeshProUGUI lifeStealText;
    [SerializeField] private TextMeshProUGUI criticalChanceText;
    [SerializeField] private TextMeshProUGUI criticalDamageText;
    [SerializeField] private TextMeshProUGUI pickupRangeText;
    [SerializeField] private TextMeshProUGUI expGainRateText;
    [SerializeField] private TextMeshProUGUI attackRangeText;
    [SerializeField] private TextMeshProUGUI luckText;

    [Header("슬라이드 설정")]
    [SerializeField] private float slideDuration = 0.25f;
    [SerializeField] private float hiddenX = -400f; // 화면 밖(왼쪽) 위치
    [SerializeField] private float shownX = 20f;    // 화면 안(보이는) 위치

    private Coroutine slideCoroutine;
    private bool isOpen;

    private void Awake()
    {
        Vector2 pos = panelRect.anchoredPosition;
        pos.x = hiddenX;
        panelRect.anchoredPosition = pos;
    }

    private void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            OpenPanel();
        }
        else if (Keyboard.current.tabKey.wasReleasedThisFrame)
        {
            ClosePanel();
        }
    }

    private void OpenPanel()
    {
        if (isOpen) return;
        isOpen = true;

        RefreshStats();
        StartSlide(shownX);
    }

    private void ClosePanel()
    {
        if (!isOpen) return;
        isOpen = false;

        StartSlide(hiddenX);
    }

    private void StartSlide(float targetX)
    {
        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
        }
        slideCoroutine = StartCoroutine(SlideRoutine(targetX));
    }

    private IEnumerator SlideRoutine(float targetX)
    {
        float startX = panelRect.anchoredPosition.x;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slideDuration;
            float x = Mathf.Lerp(startX, targetX, t);

            Vector2 pos = panelRect.anchoredPosition;
            pos.x = x;
            panelRect.anchoredPosition = pos;

            yield return null;
        }

        Vector2 finalPos = panelRect.anchoredPosition;
        finalPos.x = targetX;
        panelRect.anchoredPosition = finalPos;
    }

    private void RefreshStats()
    {
        weaponLevelText.text = $"무기 레벨: {weaponManager.GetCurrentWeaponLevel()}";

        attackPowerText.text = $"공격력: {playerStats.GetStat(StatType.AttackPower):0}";
        moveSpeedText.text = $"이동속도: {playerStats.GetStat(StatType.MoveSpeed):0.0}";
        attackSpeedText.text = $"공격속도: {playerStats.GetStat(StatType.AttackSpeed) * 100:0}%";
        maxHealthText.text = $"최대체력: {playerStats.GetStat(StatType.MaxHealth):0}";
        defenseText.text = $"방어력: {playerStats.GetStat(StatType.Defense):0}";
        dodgeChanceText.text = $"회피확률: {playerStats.GetStat(StatType.DodgeChance) * 100:0}%";
        healthRegenText.text = $"체력재생: {playerStats.GetStat(StatType.HealthRegen):0.0}/초";
        lifeStealText.text = $"흡혈확률: {playerStats.GetStat(StatType.LifeSteal) * 100:0}%";
        criticalChanceText.text = $"치명타확률: {playerStats.GetStat(StatType.CriticalChance) * 100:0}%";
        criticalDamageText.text = $"치명타피해: {playerStats.GetStat(StatType.CriticalDamage) * 100:0}%";
        pickupRangeText.text = $"픽업범위: {playerStats.GetStat(StatType.PickupRange):0.0}";
        expGainRateText.text = $"경험치획득량: {playerStats.GetStat(StatType.ExpGainRate) * 100:0}%";
        attackRangeText.text = $"공격범위: {playerStats.GetStat(StatType.AttackRange):0.0}";
        luckText.text = $"행운: {playerStats.GetStat(StatType.Luck) * 100:0}%";
    }
}