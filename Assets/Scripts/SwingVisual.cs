using UnityEngine;
using System.Collections;

public class SwingVisual : MonoBehaviour
{
    [SerializeField] private float swingDuration = 0.15f;
    [SerializeField] private float swingAngleRange = 90f;
    [SerializeField] private Transform barVisual;

    private Coroutine swingCoroutine;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void PlaySwing(Vector2 direction)
    {
        gameObject.SetActive(true);

        if (swingCoroutine != null)
        {
            StopCoroutine(swingCoroutine);
        }

        swingCoroutine = StartCoroutine(SwingRoutine(direction));
    }

    private IEnumerator SwingRoutine(Vector2 direction)
    {
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - swingAngleRange / 2f;
        float endAngle = baseAngle + swingAngleRange / 2f;

        float elapsed = 0f;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / swingDuration;

            float currentAngle = Mathf.Lerp(startAngle, endAngle, t);
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);

            yield return null;
        }

        gameObject.SetActive(false);
    }

    public void SetSwingRange(float angle)
    {
        swingAngleRange = angle;
    }

    public void SetBarLength(float length)
    {
        if (barVisual == null) return;

        barVisual.localPosition = new Vector3(length / 2f, 0, 0);

        Vector3 scale = barVisual.localScale;
        scale.x = length;
        barVisual.localScale = scale;
    }
}