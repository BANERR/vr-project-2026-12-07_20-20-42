using UnityEngine;
using UnityEngine.Events;

public class PokeToggle3D : MonoBehaviour
{
    [SerializeField] private Transform pivot;
    [SerializeField] private Renderer indicator;
    [SerializeField] private float angle = 30f;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private Color onColor = Color.green;
    [SerializeField] private Color offColor = Color.red;
    [Tooltip("Поставте галочку, якщо важіль іде в неправильний бік")]
    [SerializeField] private bool invert = true;
    public UnityEvent<bool> onChanged;

    private bool isOn;
    private float lastToggle = -10f;

    private void Start() => Apply();

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<FingerTip>() == null) return;
        if (Time.time - lastToggle < cooldown) return;
        lastToggle = Time.time;

        isOn = !isOn;
        Apply();
        onChanged?.Invoke(isOn);
    }

    private void Apply()
    {
        if (pivot != null)
        {
            float a = isOn ? -angle : angle;
            if (invert) a = -a;
            pivot.localRotation = Quaternion.Euler(a, 0, 0);
        }
        if (indicator != null)
            indicator.material.color = isOn ? onColor : offColor;
    }
}