using UnityEngine;
using TMPro;
using System.Collections;

public class FloatingText : MonoBehaviour, IPoolable
{
    [SerializeField] private TextMeshPro textMesh;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float duration = 0.8f;

    public void Setup(string text, Color color)
    {
        textMesh.text = text;
        textMesh.color = color;
    }

    private void OnEnable()
    {
        StartCoroutine(FloatRoutine());
    }

    private IEnumerator FloatRoutine()
    {
        float elapsed = 0f;
        Color startColor = textMesh.color;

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