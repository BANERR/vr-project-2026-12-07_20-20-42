using TMPro;
using UnityEngine;

public class NetStatusView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Renderer lamp;   // необов'язково

    private NetworkClient client;

    private void Start()
    {
        Subscribe();
        OnStatus(NetStatus.Idle, "");   // прибирає початковий напис «Статус візарду»
    }

    private void OnEnable()
    {
        // Якщо вже пройшов Start (панель вмикали повторно), підписуємося знову
        if (client != null) Subscribe();
    }

    private void OnDisable()
    {
        if (client != null) client.StatusChanged -= OnStatus;
    }

    private void Subscribe()
    {
        if (client == null) client = NetworkClient.Instance;
        if (client == null)
        {
            Debug.LogWarning("NetStatusView: NetworkClient не знайдено на сцені", this);
            return;
        }
        client.StatusChanged -= OnStatus;   // щоб не підписатися двічі
        client.StatusChanged += OnStatus;
    }

    private void OnStatus(NetStatus status, string message)
    {
        string text = status switch
        {
            NetStatus.Loading => "Надсилання...",
            NetStatus.Success => "Звіт надіслано",
            NetStatus.Error => "Помилка: звіт не надіслано",
            _ => ""
        };
        if (label != null) label.text = text;

        if (lamp != null)
        {
            lamp.material.color = status switch
            {
                NetStatus.Loading => Color.yellow,
                NetStatus.Success => Color.green,
                NetStatus.Error => Color.red,
                _ => Color.gray
            };
        }
    }
}