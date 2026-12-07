using UnityEngine;
using UnityEngine.Events;

public class PokeButton3D : MonoBehaviour
{
    [SerializeField] private Transform cap;
    [SerializeField] private Renderer capRenderer;
    [SerializeField] private float pressDepth = 0.012f;
    [SerializeField] private float cooldown = 0.4f;
    [SerializeField] private Color idleColor = Color.red;
    [SerializeField] private Color pressedColor = Color.green;

    [Header("Фіксація")]
    [Tooltip("Кнопка лишається втиснутою після дотику")]
    [SerializeField] private bool latch = true;
    [Tooltip("Повторний дотик відтискає кнопку")]
    [SerializeField] private bool unpressOnSecondTouch = false;

    public UnityEvent onPressed;
    public UnityEvent<bool> onLatchedChanged;

    private Vector3 capStart;
    private float lastPress = -10f;
    private int fingersInside;
    private bool latched;

    public bool IsLatched => latched;

    private void Awake()
    {
        if (cap != null) capStart = cap.localPosition;
        SetVisual(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<FingerTip>() == null) return;
        fingersInside++;
        if (fingersInside != 1) return;
        if (Time.time - lastPress < cooldown) return;
        lastPress = Time.time;

        if (!latch)
        {
            SetVisual(true);
            onPressed?.Invoke();
            return;
        }

        if (!latched)
        {
            latched = true;
            SetVisual(true);
            onPressed?.Invoke();
            onLatchedChanged?.Invoke(true);
        }
        else if (unpressOnSecondTouch)
        {
            latched = false;
            SetVisual(false);
            onLatchedChanged?.Invoke(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<FingerTip>() == null) return;
        fingersInside = Mathf.Max(0, fingersInside - 1);
        if (fingersInside > 0) return;

        // Без фіксації кнопка повертається, із фіксацією лишається втиснутою
        if (!latch) SetVisual(false);
    }

    public void ResetButton()
    {
        latched = false;
        SetVisual(false);
        onLatchedChanged?.Invoke(false);
    }

    private void SetVisual(bool pressed)
    {
        if (cap != null)
            cap.localPosition = capStart + (pressed ? new Vector3(0, 0, pressDepth) : Vector3.zero);
        if (capRenderer != null)
            capRenderer.material.color = pressed ? pressedColor : idleColor;
    }
}