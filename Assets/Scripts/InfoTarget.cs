using Oculus.Interaction;
using UnityEngine;

[RequireComponent(typeof(InteractableUnityEventWrapper))]
public class InfoTarget : MonoBehaviour
{
    [Tooltip("Якщо порожньо, береться назва об'єкта")]
    [SerializeField] private string displayName;

    private void Awake()
    {
        var wrapper = GetComponent<InteractableUnityEventWrapper>();
        wrapper.WhenHover.AddListener(Show);
        wrapper.WhenUnhover.AddListener(Hide);
    }

    private void Show()
    {
        if (InfoCard.Instance != null) InfoCard.Instance.Show(transform, displayName);
    }

    private void Hide()
    {
        if (InfoCard.Instance != null) InfoCard.Instance.Hide();
    }
}