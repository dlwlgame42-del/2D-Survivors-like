using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Boss01 : EnemyBase
{
    public static event Action OnBossDefeated;

    [Header("보스 체력바")]
    [SerializeField] private GameObject healthBarCanvasPrefab;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0, 0.6f, 0);
    private Slider healthBarSlider;
    private Transform healthBarTransform;

    [Header("패턴 설정")]
    [SerializeField] private float patternInterval = 4f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject enemyProjectilePrefab;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private float warningMarkerScale = 1f;
    [SerializeField] private int warningSortingOrder = 9;

    private enum PatternType { RadialBurst, DashCombo, Summon }
    private PatternType? lastPattern = null;
    private bool isPatternRunning;


    protected override void Awake()
    {
        base.Awake();
        SpawnHealthBar();
        SoundManager.Instance.PlayBossWarning();
    }

    private void Start()
    {
        StartCoroutine(PatternLoop());
    }

    protected override void Update()
    {
        if (!isPatternRunning)
        {
            Move();
        }
    }

    private void LateUpdate()
    {
        if (healthBarTransform != null)
        {
            healthBarTransform.position = transform.position + healthBarOffset;
        }
    }

    private IEnumerator PatternLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(patternInterval);

            isPatternRunning = true;

            PatternType chosen = ChooseNextPattern();

            switch (chosen)
            {
                case PatternType.RadialBurst:
                    yield return StartCoroutine(RadialBurstPattern());
                    break;
                case PatternType.DashCombo:
                    yield return StartCoroutine(DashComboPattern());
                    break;
                case PatternType.Summon:
                    yield return StartCoroutine(SummonPattern());
                    break;
            }

            isPatternRunning = false;
        }
    }

    private IEnumerator PatternRoutine()
    {
        isPatternRunning = true;

        yield return new WaitForSeconds(patternInterval);

        PatternType chosen = ChooseNextPattern();

        switch (chosen)
        {
            case PatternType.RadialBurst:
                yield return StartCoroutine(RadialBurstPattern());
                break;
            case PatternType.DashCombo:
                yield return StartCoroutine(DashComboPattern());
                break;
            case PatternType.Summon:
                yield return StartCoroutine(SummonPattern());
                break;
        }

        isPatternRunning = false;
    }

    private PatternType ChooseNextPattern()
    {
        var patterns = new List<(PatternType type, float weight)>
        {
            (PatternType.RadialBurst, lastPattern == PatternType.RadialBurst ? 0.3f : 1f),
            (PatternType.DashCombo, lastPattern == PatternType.DashCombo ? 0.3f : 1f),
            (PatternType.Summon, lastPattern == PatternType.Summon ? 0.3f : 1f),
        };

        float total = patterns.Sum(p => p.weight);
        float roll = UnityEngine.Random.Range(0f, total);
        float cumulative = 0f;

        foreach (var (type, weight) in patterns)
        {
            cumulative += weight;
            if (roll <= cumulative)
            {
                lastPattern = type;
                return type;
            }
        }

        lastPattern = patterns[0].type;
        return patterns[0].type;
    }

    private IEnumerator RadialBurstPattern()
    {
        int bulletCount = 12;

        for (int burst = 0; burst < 3; burst++)
        {
            for (int i = 0; i < bulletCount; i++)
            {
                float angle = (360f / bulletCount) * i;
                Vector3 dir = Quaternion.Euler(0, 0, angle) * Vector3.right;

                GameObject proj = ObjectPoolManager.Instance.Get(bulletPrefab, transform.position, Quaternion.identity);
                if (proj.TryGetComponent<ProjectileEnemy>(out var behavior))
                {
                    behavior.SetDirection(dir);
                    behavior.SetDamage(contactDamage);
                }
            }

            yield return new WaitForSeconds(0.4f);
        }
    }

    private IEnumerator DashComboPattern()
    {
        for (int i = 0; i < 3; i++)
        {
            if (target == null) yield break;

            Vector3 dashDir = (target.position - transform.position).normalized;

            yield return new WaitForSeconds(0.3f);

            float dashTime = 0.25f;
            float dashSpeed = 15f;
            float elapsed = 0f;

            while (elapsed < dashTime)
            {
                elapsed += Time.deltaTime;
                transform.position += dashDir * dashSpeed * Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator SummonPattern()
    {
        int summonCount = 8;
        List<Vector3> spawnPositions = new List<Vector3>();

        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize * 0.8f;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 camPos = cam.transform.position;

        for (int i = 0; i < summonCount; i++)
        {
            float x = UnityEngine.Random.Range(camPos.x - halfWidth, camPos.x + halfWidth);
            float y = UnityEngine.Random.Range(camPos.y - halfHeight, camPos.y + halfHeight);
            spawnPositions.Add(new Vector3(x, y, 0));
        }

        List<GameObject> markers = new List<GameObject>();
        foreach (var pos in spawnPositions)
        {
            GameObject marker = CreateWarningMarker(pos);
            markers.Add(marker);
        }

        yield return new WaitForSeconds(1f);

        foreach (var marker in markers)
        {
            Destroy(marker);
        }

        foreach (var pos in spawnPositions)
        {
            ObjectPoolManager.Instance.Get(enemyProjectilePrefab, pos, Quaternion.identity);
        }
    }

    private GameObject CreateWarningMarker(Vector3 pos)
    {
        GameObject marker = new GameObject("WarningMarker");
        marker.transform.position = pos;
        marker.transform.localScale = Vector3.one * warningMarkerScale;

        SpriteRenderer sr = marker.AddComponent<SpriteRenderer>();
        sr.sprite = warningSprite;
        sr.color = new Color(1f, 0f, 0f, 0.5f);
        sr.sortingOrder = warningSortingOrder;

        marker.AddComponent<WarningBlink>();

        return marker;
    }

    private void SpawnHealthBar()
    {
        if (healthBarCanvasPrefab == null) return;

        GameObject barObj = Instantiate(healthBarCanvasPrefab);
        healthBarTransform = barObj.transform;

        healthBarSlider = barObj.GetComponentInChildren<Slider>();

        if (healthBarSlider == null)
        {
            Debug.LogError("체력바 프리팹 안에서 Slider를 찾지 못했습니다.");
            return;
        }

        healthBarSlider.maxValue = maxHealth;
        healthBarSlider.value = maxHealth;
    }

    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);
        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }
    }

    protected override void Die()
    {
        OnBossDefeated?.Invoke();

        if (healthBarTransform != null)
        {
            Destroy(healthBarTransform.gameObject);
        }

        base.Die();
    }
}
