using TMPro;
using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class InfoCard : MonoBehaviour
{
    public static InfoCard Instance { get; private set; }

    [SerializeField] private float heightAboveTarget = 0.3f;
    [Tooltip("Мінімальна зміна відстані (м), після якої текст оновлюється")]
    [SerializeField] private float textUpdateStep = 0.1f;

    private Canvas canvas;
    private TMP_Text descriptionText;
    private Transform head;
    private Transform target;
    private Collider targetCollider;
    private string displayName;
    private float lastDistance = -1f;
    public static bool CardsEnabled = true;

    private void Awake()
    {
        Instance = this;
        canvas = GetComponent<Canvas>();

        // Шукаємо дочірній об'єкт "Description" і беремо з нього TMP-текст
        Transform desc = transform.Find("Description");
        if (desc != null) descriptionText = desc.GetComponent<TMP_Text>();
        if (descriptionText == null) descriptionText = GetComponentInChildren<TMP_Text>(true);

        if (descriptionText == null)
            Debug.LogError("InfoCard: не знайдено TMP-текст (потрібен дочірній об'єкт Description)", this);

        Hide();
    }

    public void Show(Transform newTarget, string nameToShow)
    {
        if (!CardsEnabled) return;
        target = newTarget;
        targetCollider = newTarget.GetComponentInChildren<Collider>();
        displayName = string.IsNullOrEmpty(nameToShow) ? newTarget.name : nameToShow;
        lastDistance = -1f;          // примусово оновити текст при новій мішені
        canvas.enabled = true;
        Refresh();
    }

    public void Hide()
    {
        target = null;
        canvas.enabled = false;
    }

    private void LateUpdate()
    {
        if (target != null) Refresh();
    }

    private void Refresh()
    {
        if (descriptionText == null || target == null) return;

        if (head == null && Camera.main != null) head = Camera.main.transform;
        if (head == null) return;

        // Позиція над мішенню
        float topY = targetCollider != null ? targetCollider.bounds.max.y : target.position.y;
        transform.position = new Vector3(target.position.x, topY + heightAboveTarget, target.position.z);

        // Поворот до гравця
        Vector3 dir = transform.position - head.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);

        // Текст оновлюємо лише коли відстань помітно змінилась
        float d = Vector3.Distance(head.position, target.position);
        if (lastDistance < 0f || Mathf.Abs(d - lastDistance) >= textUpdateStep)
        {
            lastDistance = d;
            descriptionText.text = $"<b>{displayName}</b>\nВідстань: {d:F1} м";
        }
    }
}