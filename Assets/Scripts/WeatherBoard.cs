using TMPro;
using UnityEngine;

public class WeatherBoard : MonoBehaviour
{
    [Header("Місце (змініть на своє)")]
    [SerializeField] private string cityName = "Київ";
    [SerializeField] private double latitude = 50.45;
    [SerializeField] private double longitude = 30.52;

    [Header("UI")]
    [SerializeField] private TMP_Text dataText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Renderer statusLamp;   // необов'язково

    private void OnEnable()
    {
        if (NetworkClient.Instance != null)
            NetworkClient.Instance.StatusChanged += OnStatus;
    }

    private void OnDisable()
    {
        if (NetworkClient.Instance != null)
            NetworkClient.Instance.StatusChanged -= OnStatus;
    }

    private void Start()
    {
        // підписка могла не відбутися, якщо NetworkClient ще не існував в OnEnable
        if (NetworkClient.Instance != null)
        {
            NetworkClient.Instance.StatusChanged -= OnStatus;
            NetworkClient.Instance.StatusChanged += OnStatus;
        }
        dataText.text = $"<b>{cityName}</b>\nНатисніть кнопку,\nщоб отримати дані";
        OnStatus(NetStatus.Idle, "Очікування");
    }

    // Викликається кнопкою
    public void Refresh()
    {
        string lat = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string lon = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string url = "https://api.open-meteo.com/v1/forecast" +
                     $"?latitude={lat}&longitude={lon}" +
                     "&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

        NetworkClient.Instance.Get(url, OnData, null);
    }

    private void OnData(string json)
    {
        var data = JsonUtility.FromJson<WeatherResponse>(json);
        if (data == null || data.current == null)
        {
            dataText.text = "Некоректна відповідь сервера";
            return;
        }

        var c = data.current;
        var u = data.current_units;
        dataText.text =
            $"<b>{cityName}</b>\n" +
            $"Температура: {c.temperature_2m:F1} {u.temperature_2m}\n" +
            $"Вологість: {c.relative_humidity_2m:F0} {u.relative_humidity_2m}\n" +
            $"Вітер: {c.wind_speed_10m:F1} {u.wind_speed_10m}\n" +
            $"<size=70%>Оновлено: {System.DateTime.Now:HH:mm:ss}</size>";
    }

    private void OnStatus(NetStatus status, string message)
    {
        if (statusText != null)
            statusText.text = message;

        if (statusLamp != null)
        {
            statusLamp.material.color = status switch
            {
                NetStatus.Loading => Color.yellow,
                NetStatus.Success => Color.green,
                NetStatus.Error => Color.red,
                _ => Color.gray
            };
        }
    }
}