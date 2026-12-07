using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Покроковий візард (state machine): екрани інструктажу та тестових питань,
/// перевірка відповідей і фіксація фінального результату.
/// Повісьте на WizardPanel. Якщо поля UI не прив'язані, скрипт сам знайде
/// елементи за іменами (Title, Text, TextProgress, Button1..4, ButtonBack,
/// ButtonNext, ButtonRestart). Якщо кроки порожні, підставляються приклади.
/// Після завершення надсилає звіт на сервер через ReportSender.
/// </summary>
public class WizardController : MonoBehaviour
{
    public enum StepType { Instruction, Question }
    public enum WizardState { Instruction, Question, Result }

    [Serializable]
    public class WizardStep
    {
        public StepType type;
        public string title;
        [TextArea(2, 6)] public string text;

        [Header("Тільки для питань")]
        public string[] answers;
        public int correctIndex;
    }

    [Serializable]
    private class WizardResult
    {
        public string userName;
        public int correct;
        public int total;
        public float percent;
        public bool passed;
        public float seconds;
        public string date;
    }

    private const string KeyName = "form_name";          // ім'я з TabletForm
    private const string KeyLastResult = "wizard_last_result";

    [Header("Кроки")]
    [SerializeField] private WizardStep[] steps;
    [Range(0f, 1f)][SerializeField] private float passThreshold = 0.7f;

    [Header("UI (можна не заповнювати: знайдеться за іменами)")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Button[] answerButtons;     // Button1..Button4
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button restartButton;       // показується лише на результаті

    [Header("Кольори відповідей")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color correctColor = new Color(0.4f, 0.9f, 0.4f);
    [SerializeField] private Color wrongColor = new Color(0.95f, 0.4f, 0.4f);

    private WizardState state;
    private int index;
    private int[] given;            // обрана відповідь на кожен крок (-1 = немає)
    private float startTime;
    private TMP_Text nextLabel;
    private ReportSender reporter;  // надсилання звіту на сервер (лаба 5)

    private void Awake()
    {
        AutoBind();

        reporter = FindFirstObjectByType<ReportSender>();
        if (reporter == null)
            Debug.LogWarning("WizardController: ReportSender не знайдено, звіт не надсилатиметься.", this);

        if (StepsAreEmpty())
        {
            Debug.LogWarning("WizardController: кроки порожні, використовую приклад. " +
                             "Заповніть Steps в інспекторі, щоб задати свої.", this);
            steps = BuildSampleSteps();
        }

        nextLabel = nextButton != null ? nextButton.GetComponentInChildren<TMP_Text>(true) : null;

        if (nextButton != null) nextButton.onClick.AddListener(Next);
        if (backButton != null) backButton.onClick.AddListener(Back);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int captured = i;
            answerButtons[i].onClick.AddListener(() => OnAnswer(captured));
        }
    }

    private void OnEnable()
    {
        if (steps != null && steps.Length > 0) Restart();
    }

    // ---------- Автопошук елементів і перевірка кроків ----------

    private void AutoBind()
    {
        if (titleText == null) titleText = FindComp<TMP_Text>("Title");
        if (bodyText == null) bodyText = FindComp<TMP_Text>("Text");
        if (progressText == null) progressText = FindComp<TMP_Text>("TextProgress");
        if (backButton == null) backButton = FindComp<Button>("ButtonBack");
        if (nextButton == null) nextButton = FindComp<Button>("ButtonNext");
        if (restartButton == null) restartButton = FindComp<Button>("ButtonRestart");

        bool buttonsOk = answerButtons != null && answerButtons.Length > 0;
        if (buttonsOk)
        {
            foreach (Button b in answerButtons)
            {
                if (b == null) { buttonsOk = false; break; }
            }
        }

        if (!buttonsOk)
        {
            var list = new List<Button>();
            for (int i = 1; i <= 4; i++)
            {
                Button b = FindComp<Button>("Button" + i);
                if (b != null) list.Add(b);
            }
            answerButtons = list.ToArray();
        }
    }

    private bool StepsAreEmpty()
    {
        if (steps == null || steps.Length == 0) return true;

        foreach (WizardStep s in steps)
        {
            if (s == null) continue;
            if (!string.IsNullOrWhiteSpace(s.title) || !string.IsNullOrWhiteSpace(s.text))
                return false;
        }
        return true;
    }

    private T FindComp<T>(string objectName) where T : Component
    {
        Transform t = FindDeep(transform, objectName);
        return t != null ? t.GetComponent<T>() : null;
    }

    private static Transform FindDeep(Transform root, string objectName)
    {
        foreach (Transform child in root)
        {
            if (child.name == objectName) return child;
            Transform found = FindDeep(child, objectName);
            if (found != null) return found;
        }
        return null;
    }

    // ---------- Переходи між станами ----------

    public void Restart()
    {
        given = new int[steps.Length];
        for (int i = 0; i < given.Length; i++) given[i] = -1;

        index = 0;
        startTime = Time.time;

        if (reporter != null) reporter.BeginSession();

        ShowStep();
    }

    private void Next()
    {
        if (state == WizardState.Result) return;

        // На питанні не пускаємо далі, поки не обрано відповідь
        if (steps[index].type == StepType.Question && given[index] < 0) return;

        if (index >= steps.Length - 1)
        {
            ShowResult();
            return;
        }

        index++;
        ShowStep();
    }

    private void Back()
    {
        if (state == WizardState.Result)
        {
            index = steps.Length - 1;
            ShowStep();
            return;
        }

        if (index <= 0) return;
        index--;
        ShowStep();
    }

    // ---------- Відображення ----------

    private void ShowStep()
    {
        WizardStep step = steps[index];
        state = step.type == StepType.Question ? WizardState.Question : WizardState.Instruction;

        SetText(titleText, step.title);
        SetText(bodyText, step.text);
        SetText(progressText, $"Крок {index + 1} / {steps.Length}");

        bool isQuestion = state == WizardState.Question;
        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool visible = isQuestion && step.answers != null && i < step.answers.Length;
            answerButtons[i].gameObject.SetActive(visible);
            if (!visible) continue;

            SetButtonLabel(answerButtons[i], step.answers[i]);
        }

        if (isQuestion) RefreshAnswerColors();

        SetActive(backButton, index > 0);
        SetActive(nextButton, true);
        SetActive(restartButton, false);
        UpdateNextButton();
    }

    private void ShowResult()
    {
        state = WizardState.Result;

        WizardResult result = BuildResult();
        SaveResult(result);

        // Надсилаємо звіт на сервер (POST, лаба 5)
        if (reporter != null)
            reporter.SendReport(result.userName, result.total, result.correct, result.passed, result.seconds);

        SetText(titleText, result.passed ? "Тест пройдено" : "Тест не пройдено");
        SetText(bodyText,
            $"Користувач: {result.userName}\n" +
            $"Правильних відповідей: {result.correct} з {result.total} ({result.percent:0}%)\n" +
            $"Час: {FormatTime(result.seconds)}\n" +
            $"Результат: {(result.passed ? "залік" : "незалік")}");
        SetText(progressText, "Підсумок");

        foreach (Button b in answerButtons) b.gameObject.SetActive(false);

        SetActive(backButton, true);
        SetActive(nextButton, false);
        SetActive(restartButton, true);
    }

    // ---------- Відповіді ----------

    private void OnAnswer(int answerIndex)
    {
        if (state != WizardState.Question) return;
        if (given[index] >= 0) return;   // відповідь уже зафіксована, змінити не можна

        given[index] = answerIndex;

        // Реєструємо помилку для звіту
        if (answerIndex != steps[index].correctIndex && reporter != null)
            reporter.RegisterError($"{steps[index].title}: обрано \"{steps[index].answers[answerIndex]}\"");

        RefreshAnswerColors();
        UpdateNextButton();
    }

    // Підсвічування: до відповіді нейтрально; після правильна зелена, хибна червона
    private void RefreshAnswerColors()
    {
        WizardStep step = steps[index];
        bool answered = given[index] >= 0;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (!answerButtons[i].gameObject.activeSelf) continue;

            Color c = normalColor;
            if (answered)
            {
                if (i == step.correctIndex) c = correctColor;
                else if (i == given[index]) c = wrongColor;
            }
            SetButtonColor(answerButtons[i], c);
        }
    }

    private void UpdateNextButton()
    {
        if (nextButton == null) return;

        bool needAnswer = steps[index].type == StepType.Question && given[index] < 0;
        nextButton.interactable = !needAnswer;

        bool last = index >= steps.Length - 1;
        if (nextLabel != null) nextLabel.text = last ? "Завершити" : "Далі";
    }

    // ---------- Підрахунок і збереження результату ----------

    private WizardResult BuildResult()
    {
        int total = 0, correct = 0;
        for (int i = 0; i < steps.Length; i++)
        {
            if (steps[i].type != StepType.Question) continue;
            total++;
            if (given[i] == steps[i].correctIndex) correct++;
        }

        float percent = total > 0 ? 100f * correct / total : 100f;

        string name = PlayerPrefs.GetString(KeyName, "");
        if (string.IsNullOrWhiteSpace(name)) name = "гравець";

        return new WizardResult
        {
            userName = name,
            correct = correct,
            total = total,
            percent = percent,
            passed = total == 0 || (float)correct / total >= passThreshold,
            seconds = Time.time - startTime,
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
    }

    private void SaveResult(WizardResult result)
    {
        string json = JsonUtility.ToJson(result, true);

        PlayerPrefs.SetString(KeyLastResult, json);
        PlayerPrefs.Save();

        try
        {
            string path = Path.Combine(Application.persistentDataPath, "wizard_results.txt");
            File.AppendAllText(path, json + Environment.NewLine);
            Debug.Log($"WizardController: результат збережено в {path}\n{json}");
        }
        catch (Exception e)
        {
            Debug.LogWarning("WizardController: не вдалося записати файл результату: " + e.Message);
        }
    }

    // ---------- Приклад кроків ----------

    private static WizardStep[] BuildSampleSteps()
    {
        return new[]
        {
            new WizardStep
            {
                type = StepType.Instruction,
                title = "Вітаємо",
                text = "Це короткий інструктаж з безпеки у віртуальній реальності. " +
                       "Прочитайте кожен крок і дайте відповіді на питання."
            },
            new WizardStep
            {
                type = StepType.Instruction,
                title = "Підготовка простору",
                text = "Перед початком переконайтеся, що навколо достатньо вільного місця: " +
                       "немає гострих предметів, сходів і крихких речей."
            },
            new WizardStep
            {
                type = StepType.Question,
                title = "Питання 1",
                text = "Що потрібно зробити перед початком роботи у VR?",
                answers = new[]
                {
                    "Прибрати перешкоди навколо",
                    "Одразу почати рухатися",
                    "Вимкнути контролери"
                },
                correctIndex = 0
            },
            new WizardStep
            {
                type = StepType.Instruction,
                title = "Керування",
                text = "Щоб обрати елемент, наведіть промінь контролера на кнопку " +
                       "та натисніть тригер."
            },
            new WizardStep
            {
                type = StepType.Question,
                title = "Питання 2",
                text = "Як обрати кнопку в меню?",
                answers = new[]
                {
                    "Навести промінь і натиснути тригер",
                    "Крикнути на шолом",
                    "Потрясти контролером"
                },
                correctIndex = 0
            },
            new WizardStep
            {
                type = StepType.Question,
                title = "Питання 3",
                text = "Що робити, якщо виникло запаморочення?",
                answers = new[]
                {
                    "Продовжити, щоб звикнути",
                    "Зняти шолом і відпочити",
                    "Пришвидшити рухи"
                },
                correctIndex = 1
            }
        };
    }

#if UNITY_EDITOR
    // Права кнопка миші на заголовку компонента -> «Заповнити приклад кроків»
    [ContextMenu("Заповнити приклад кроків")]
    private void FillSampleSteps()
    {
        steps = BuildSampleSteps();
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    // ---------- Допоміжне ----------

    private static string FormatTime(float seconds)
    {
        int s = Mathf.RoundToInt(seconds);
        return $"{s / 60:00}:{s % 60:00}";
    }

    private static void SetText(TMP_Text t, string value)
    {
        if (t != null) t.text = value;
    }

    private static void SetActive(Button b, bool active)
    {
        if (b != null) b.gameObject.SetActive(active);
    }

    private static void SetButtonLabel(Button b, string label)
    {
        TMP_Text t = b.GetComponentInChildren<TMP_Text>(true);
        if (t != null) t.text = label;
    }

    private static void SetButtonColor(Button b, Color c)
    {
        if (b.targetGraphic != null) b.targetGraphic.color = c;
    }
}