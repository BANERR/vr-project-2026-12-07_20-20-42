using System.Collections;
using Oculus.Interaction;
using UnityEngine;

public class AutoSnapRelease : MonoBehaviour
{
    [SerializeField] private SnapInteractor snapInteractor;
    [Tooltip("Усі GrabInteractable / HandGrabInteractable цього куба")]
    [SerializeField] private Behaviour[] grabInteractables;
    [SerializeField] private float reenableDelay = 0.3f;

    private bool _busy;
    private bool _locked;

    private void Update()
    {
        var state = snapInteractor.State;

        // Після прикріплення чекаємо, поки куб вийде із зони
        if (_locked)
        {
            if (state == InteractorState.Normal)
                _locked = false;
            return;
        }

        if (_busy) return;

        if (state == InteractorState.Hover)
            StartCoroutine(ReleaseRoutine());
    }

    private IEnumerator ReleaseRoutine()
    {
        _busy = true;
        _locked = true;

        foreach (var g in grabInteractables) g.enabled = false;

        yield return new WaitForSeconds(reenableDelay);

        foreach (var g in grabInteractables) g.enabled = true;

        _busy = false;
    }
}