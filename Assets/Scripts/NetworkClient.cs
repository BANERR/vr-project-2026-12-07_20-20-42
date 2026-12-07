using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public enum NetStatus { Idle, Loading, Success, Error }

public class NetworkClient : MonoBehaviour
{
    public static NetworkClient Instance { get; private set; }

    [SerializeField] private int timeoutSeconds = 10;

    public NetStatus Status { get; private set; } = NetStatus.Idle;
    public string LastMessage { get; private set; } = "";

    // Підписуються UI-індикатори: (статус, повідомлення)
    public event Action<NetStatus, string> StatusChanged;

    private void Awake()
    {
        Instance = this;
    }

    public void Get(string url, Action<string> onSuccess, Action<string> onError = null)
    {
        StartCoroutine(SendRoutine(UnityWebRequest.Get(url), onSuccess, onError));
    }

    public void PostJson(string url, string json, Action<string> onSuccess, Action<string> onError = null)
    {
        var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        StartCoroutine(SendRoutine(req, onSuccess, onError));
    }

    private IEnumerator SendRoutine(UnityWebRequest req, Action<string> onSuccess, Action<string> onError)
    {
        SetStatus(NetStatus.Loading, "Завантаження...");
        req.timeout = timeoutSeconds;

        using (req)
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                SetStatus(NetStatus.Success, $"OK ({req.responseCode})");
                onSuccess?.Invoke(req.downloadHandler.text);
            }
            else
            {
                string msg = req.result == UnityWebRequest.Result.ConnectionError
                    ? "Помилка з'єднання"
                    : $"Помилка {req.responseCode}: {req.error}";
                SetStatus(NetStatus.Error, msg);
                onError?.Invoke(msg);
            }
        }
    }

    private void SetStatus(NetStatus status, string message)
    {
        Status = status;
        LastMessage = message;
        StatusChanged?.Invoke(status, message);
    }
}