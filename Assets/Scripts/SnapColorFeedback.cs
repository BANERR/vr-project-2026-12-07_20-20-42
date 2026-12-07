using Oculus.Interaction;
using UnityEngine;

public class SnapColorFeedback : MonoBehaviour
{
    [SerializeField] private SnapInteractable snapInteractable;
    [Tooltip("Що фарбувати: платформа, куб або обидва")]
    [SerializeField] private Renderer[] renderersToTint;
    [SerializeField] private Color snappedColor = Color.green;

    private Color[] _originalColors;

    private void Awake()
    {
        _originalColors = new Color[renderersToTint.Length];
        for (int i = 0; i < renderersToTint.Length; i++)
            _originalColors[i] = renderersToTint[i].material.color;
    }

    private void OnEnable()
    {
        snapInteractable.WhenSelectingInteractorAdded.Action += OnSnapped;
        snapInteractable.WhenSelectingInteractorRemoved.Action += OnReleased;
    }

    private void OnDisable()
    {
        snapInteractable.WhenSelectingInteractorAdded.Action -= OnSnapped;
        snapInteractable.WhenSelectingInteractorRemoved.Action -= OnReleased;
    }

    private void OnSnapped(SnapInteractor interactor)
    {
        foreach (var r in renderersToTint)
            r.material.color = snappedColor;
    }

    private void OnReleased(SnapInteractor interactor)
    {
        for (int i = 0; i < renderersToTint.Length; i++)
            renderersToTint[i].material.color = _originalColors[i];
    }
}