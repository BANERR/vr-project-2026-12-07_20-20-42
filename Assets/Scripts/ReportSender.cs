using System;
using System.Collections.Generic;
using UnityEngine;

public class ReportSender : MonoBehaviour
{
    [SerializeField] private string endpoint = "https://httpbin.org/post";

    private string sessionId;
    private DateTime startTime;
    private int errors;
    private readonly List<string> errorLog = new List<string>();

    public event Action<bool> ReportFinished;   // true = успіх (для індикатора)

    private void Awake()
    {
        sessionId = Guid.NewGuid().ToString("N").Substring(0, 8);
    }

    public void BeginSession()
    {
        startTime = DateTime.UtcNow;
        errors = 0;
        errorLog.Clear();
    }

    public void RegisterError(string description)
    {
        errors++;
        errorLog.Add(description);
    }

    public void SendReport(string userName, int totalQuestions, int correct, bool passed, float seconds)
    {
        var report = new WizardReport
        {
            sessionId = sessionId,
            playerName = userName,
            startedAt = startTime.ToString("o"),
            finishedAt = DateTime.UtcNow.ToString("o"),
            durationSeconds = seconds,
            totalSteps = totalQuestions,
            correctAnswers = correct,
            errors = errors,
            errorLog = errorLog.ToArray(),
            device = SystemInfo.deviceModel
        };

        string json = JsonUtility.ToJson(report, true);
        Debug.Log("Надсилаю звіт:\n" + json);

        NetworkClient.Instance.PostJson(endpoint, json,
            resp => { Debug.Log("Сервер відповів:\n" + resp); ReportFinished?.Invoke(true); },
            err => { Debug.LogError("Звіт не надіслано: " + err); ReportFinished?.Invoke(false); });
    }
}