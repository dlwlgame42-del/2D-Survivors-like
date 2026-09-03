using UnityEngine;
using TMPro;
using System.Collections;

public class FloatingText : MonoBehaviour, IPoolable
{
    [SerializeField] private TextMeshPro textMesh;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float duration = 0.8f;

    private Coroutine floatCoroutine;

    public void Setup(string text, Color color, bool isBold = false)
    {
        textMesh.text = text;
        textMesh.color = color;
        textMesh.fontStyle = isBold ? FontStyles.Bold : FontStyles.Normal;

        if (floatCoroutine != null)
        {
            StopCoroutine(floatCoroutine);
        }
        floatCoroutine = StartCoroutine(FloatRoutine(color));
    }

    private IEnumerator FloatRoutine(Color startColor)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position += Vector3.up * floatSpeed * Time.deltaTime;

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, t);
            textMesh.color = c;

            yield return null;
        }

        ObjectPoolManager.Instance.Release(gameObject);
    }

    public void OnGetFromPool()
    {
    }

    public void OnReleaseToPool()
    {
    }
}