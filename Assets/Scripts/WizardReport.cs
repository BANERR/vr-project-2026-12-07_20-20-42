using System;

[Serializable]
public class WizardReport
{
    public string sessionId;      // ідентифікатор сесії
    public string playerName;     // з форми лаби 3 (PlayerPrefs)
    public string startedAt;      // ISO 8601
    public string finishedAt;
    public float durationSeconds; // час виконання
    public int totalSteps;
    public int correctAnswers;
    public int errors;            // кількість помилок
    public string[] errorLog;     // що саме було неправильно
    public string device;
}