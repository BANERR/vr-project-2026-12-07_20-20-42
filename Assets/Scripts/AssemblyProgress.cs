using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class AssemblyProgress : MonoBehaviour
{
    [Header("Смуга (Track і Fill мають однаковий батьківський об'єкт)")]
    [SerializeField] private Transform track;
    [SerializeField] private Transform fill;
    [SerializeField] private Renderer fillRenderer;
    [SerializeField] private TMP_Text percentText;   // необов'язково

    [Header("Налаштування")]
    [SerializeField] private bool requireOrder = true;
    [SerializeField] private float animSpeed = 2f;
    [SerializeField] private Color progressColor = Color.yellow;
    [SerializeField] private Color doneColor = Color.green;

    public UnityEvent onCompleted;

    private bool cubeDone, buttonDone, toggleDone;
    private float target, shown;
    private bool completedFired;

    // Підключаються через події (Dynamic bool)
    public void SetCube(bool v) { cubeDone = v; Recalc(); }
    public void SetButton(bool v) { buttonDone = v; Recalc(); }
    public void SetToggle(bool v) { toggleDone = v; Recalc(); }

    private void Start() => Recalc();

    private void Recalc()
    {
        int steps = 0;
        bool c = cubeDone;
        bool b = buttonDone && (!requireOrder || c);
        bool t = toggleDone && (!requireOrder || b);
        if (c) steps++;
        if (b) steps++;
        if (t) steps++;

        target = steps / 3f;

        bool complete = steps == 3;
        if (complete && !completedFired) { completedFired = true; onCompleted?.Invoke(); }
        if (!complete) completedFired = false;
    }

    private void Update()
    {
        shown = Mathf.MoveTowards(shown, target, animSpeed * Time.deltaTime);
        Draw(shown);
    }

    private void Draw(float p)
    {
        if (track == null || fill == null) return;

        float width = track.localScale.x;
        float left = track.localPosition.x - width * 0.5f;
        float len = Mathf.Max(0.0001f, width * p);

        Vector3 s = fill.localScale;
        fill.localScale = new Vector3(len, s.y, s.z);
        Vector3 pos = fill.localPosition;
        fill.localPosition = new Vector3(left + len * 0.5f, track.localPosition.y, pos.z);

        if (fillRenderer != null)
            fillRenderer.material.color = Mathf.Approximately(target, 1f) ? doneColor : progressColor;

        if (percentText != null)
            percentText.text = Mathf.RoundToInt(p * 100f) + "%";
    }
}