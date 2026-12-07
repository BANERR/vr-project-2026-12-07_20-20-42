using UnityEngine;
using UnityEngine.Events;

public class PokeSlider3D : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private Transform handle;
    [SerializeField] private Transform fill;
    [SerializeField] private Renderer handleRenderer;
    [SerializeField, Range(0f, 1f)] private float value = 0f;

    [Header("Кольори")]
    [SerializeField] private Color idleColor = Color.white;
    [SerializeField] private Color activeColor = Color.green;

    [Header("Відпускання")]
    [Tooltip("На яку відстань палець може відійти від рейки по Y/Z, перш ніж слайдер його відпустить")]
    [SerializeField] private float releaseDistance = 0.12f;

    public UnityEvent<float> onValueChanged;

    private Transform finger;

    public float Value => value;

    private void Start()
    {
        SetColor(idleColor);
        Apply(true);   // виставити ручку й значення на старті
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finger != null) return;
        if (other.GetComponent<FingerTip>() == null) return;

        finger = other.transform;
        SetColor(activeColor);
    }

    private void OnTriggerExit(Collider other)
    {
        // Нічого не робимо: відпускання перевіряється в Update за відстанню
    }

    private void Update()
    {
        if (finger == null) return;

        Vector3 p = transform.InverseTransformPoint(finger.position);

        // Відпускаємо, якщо палець далеко від рейки по Y/Z
        if (Mathf.Abs(p.y) > releaseDistance || Mathf.Abs(p.z) > releaseDistance + 0.03f)
        {
            finger = null;
            SetColor(idleColor);
            return;
        }

        Vector3 a = startPoint.localPosition;
        Vector3 b = endPoint.localPosition;
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);

        if (!Mathf.Approximately(t, value))
        {
            value = t;
            Apply(true);
        }
    }

    private void Apply(bool notify)
    {
        Vector3 a = startPoint.localPosition;
        Vector3 b = endPoint.localPosition;
        Vector3 pos = Vector3.Lerp(a, b, value);

        if (handle != null)
            handle.localPosition = new Vector3(pos.x, pos.y, handle.localPosition.z);

        if (fill != null)
        {
            float length = Mathf.Max(0.001f, Vector3.Distance(a, b) * value);
            fill.localScale = new Vector3(length, fill.localScale.y, fill.localScale.z);
            fill.localPosition = new Vector3(a.x + length * 0.5f, a.y, fill.localPosition.z);
        }

        if (notify) onValueChanged?.Invoke(value);
    }

    private void SetColor(Color c)
    {
        if (handleRenderer != null) handleRenderer.material.color = c;
    }
}