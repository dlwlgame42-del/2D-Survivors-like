using UnityEngine;

public class WarningBlink : MonoBehaviour
{
    [SerializeField] private float blinkSpeed = 8f;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float alpha = Mathf.PingPong(Time.time * blinkSpeed, 0.5f) + 0.2f;
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }
}