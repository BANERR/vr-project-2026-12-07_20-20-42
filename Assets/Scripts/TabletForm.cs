using Microsoft.MixedReality.Toolkit.Experimental.UI;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TabletForm : MonoBehaviour
{
    private const string KeyInfo = "form_info";
    private const string KeyVolume = "form_volume";
    private const string KeyName = "form_name";

    private const bool DefaultInfo = true;
    private const float DefaultVolume = 0.8f;
    private const string DefaultName = "";

    private Toggle infoToggle;
    private Slider volumeSlider;
    private TMP_InputField nameInput;
    private TMP_Text statusText;
    private TMP_Text volumeText;
    private Button saveButton;
    private Button resetButton;

    // true, поки наша форма «володіє» клавіатурою
    private bool keyboardOpenedByUs;

    private void Awake()
    {
        infoToggle = GetComponentInChildren<Toggle>(true);
        volumeSlider = GetComponentInChildren<Slider>(true);
        nameInput = GetComponentInChildren<TMP_InputField>(true);

        statusText = FindText("StatusText");
        volumeText = FindText("VolumeText");

        saveButton = FindButton("SaveButton");
        resetButton = FindButton("ResetButton");

        if (infoToggle == null || volumeSlider == null || nameInput == null ||
            saveButton == null || resetButton == null)
        {
            Debug.LogError("TabletForm: не знайдено один з елементів форми " +
                           $"(toggle={infoToggle}, slider={volumeSlider}, input={nameInput}, " +
                           $"save={saveButton}, reset={resetButton})", this);
            enabled = false;
            return;
        }

        saveButton.onClick.AddListener(Save);
        resetButton.onClick.AddListener(ResetToDefaults);
        infoToggle.onValueChanged.AddListener(ApplyInfo);
        volumeSlider.onValueChanged.AddListener(ApplyVolume);
        nameInput.onSelect.AddListener(OpenKeyboard);

        Load();
    }

    private void Update()
    {
        // Поки клавіатура відкрита — постійно копіюємо текст в інпут,
        // щоб значення вже було в ньому до того, як клавіатура щось очистить.
        if (!keyboardOpenedByUs) return;

        var kb = NonNativeKeyboard.Instance;
        if (kb == null || kb.InputField == null || !kb.gameObject.activeInHierarchy) return;

        if (nameInput.text != kb.InputField.text)
        {
            nameInput.SetTextWithoutNotify(kb.InputField.text);
        }
    }

    private void OnDisable()
    {
        UnsubscribeKeyboard();
        keyboardOpenedByUs = false;
    }

    // ---------- Клавіатура ----------

    private void OpenKeyboard(string _)
    {
        var kb = NonNativeKeyboard.Instance;
        if (kb == null)
        {
            Debug.LogWarning("TabletForm: NonNativeKeyboard не знайдено в сцені");
            return;
        }

        UnsubscribeKeyboard();
        kb.OnTextSubmitted += OnKeyboardSubmitted;
        kb.OnClosed += OnKeyboardClosed;

        keyboardOpenedByUs = true;
        kb.PresentKeyboard(nameInput.text);
        PlaceKeyboardInFrontOfUser(kb.transform);
    }

    private void UnsubscribeKeyboard()
    {
        var kb = NonNativeKeyboard.Instance;
        if (kb == null) return;
        kb.OnTextSubmitted -= OnKeyboardSubmitted;
        kb.OnClosed -= OnKeyboardClosed;
    }

    private void CloseKeyboard()
    {
        var kb = NonNativeKeyboard.Instance;
        keyboardOpenedByUs = false;
        if (kb == null) return;

        // Спершу відписуємось, щоб події закриття не чіпали значення інпута
        UnsubscribeKeyboard();

        if (kb.gameObject.activeInHierarchy)
        {
            kb.Close();
        }
    }

    private void PlaceKeyboardInFrontOfUser(Transform keyboard)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("TabletForm: немає камери з тегом MainCamera");
            return;
        }

        Vector3 flatForward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        Vector3 pos = cam.transform.position + flatForward * 0.6f;
        pos.y = cam.transform.position.y - 0.3f;

        keyboard.position = pos;
        keyboard.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
    }

    private void OnKeyboardSubmitted(object sender, EventArgs e)
    {
        // Enter на клавіатурі: беремо текст (Update вже його скопіював, це страховка)
        var kb = NonNativeKeyboard.Instance;
        if (kb != null && kb.InputField != null && !string.IsNullOrEmpty(kb.InputField.text))
        {
            nameInput.SetTextWithoutNotify(kb.InputField.text);
        }
        SetStatus("Ім'я введено, натисніть «Зберегти»");
    }

    private void OnKeyboardClosed(object sender, EventArgs e)
    {
        // Текст НЕ читаємо: при закритті клавіатура вже може бути порожньою.
        // Інпут уже містить останнє значення завдяки Update().
        keyboardOpenedByUs = false;
        UnsubscribeKeyboard();
    }

    // ---------- Пошук елементів ----------

    private TMP_Text FindText(string objectName)
    {
        Transform t = FindDeep(transform, objectName);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    private Button FindButton(string objectName)
    {
        Transform t = FindDeep(transform, objectName);
        return t != null ? t.GetComponent<Button>() : null;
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

    // ---------- Збереження / завантаження ----------

    private void Load()
    {
        infoToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(KeyInfo, DefaultInfo ? 1 : 0) == 1);
        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(KeyVolume, DefaultVolume));
        nameInput.SetTextWithoutNotify(PlayerPrefs.GetString(KeyName, DefaultName));

        ApplyInfo(infoToggle.isOn);
        ApplyVolume(volumeSlider.value);
        SetStatus("Налаштування завантажено");
    }

    private void Save()
    {
        // 1. Беремо актуальний текст (з клавіатури, якщо вона ще відкрита)
        string value = nameInput.text;
        var kb = NonNativeKeyboard.Instance;
        if (keyboardOpenedByUs && kb != null && kb.InputField != null &&
            kb.gameObject.activeInHierarchy)
        {
            value = kb.InputField.text;
        }
        value = (value ?? string.Empty).Trim();

        // 2. Закриваємо клавіатуру
        CloseKeyboard();

        // 3. Повертаємо значення в інпут і тримаємо його там
        nameInput.SetTextWithoutNotify(value);
        nameInput.DeactivateInputField();
        StartCoroutine(RestoreNameNextFrame(value));

        // 4. Зберігаємо
        PlayerPrefs.SetInt(KeyInfo, infoToggle.isOn ? 1 : 0);
        PlayerPrefs.SetFloat(KeyVolume, volumeSlider.value);
        PlayerPrefs.SetString(KeyName, value);
        PlayerPrefs.Save();

        string n = string.IsNullOrWhiteSpace(value) ? "гравець" : value;
        SetStatus($"Збережено для: {n}");
    }

    // Якщо клавіатура щось очистила із запізненням — повертаємо збережене значення
    private IEnumerator RestoreNameNextFrame(string value)
    {
        yield return null;
        if (nameInput.text != value) nameInput.SetTextWithoutNotify(value);
        yield return null;
        if (nameInput.text != value) nameInput.SetTextWithoutNotify(value);
    }

    private void ResetToDefaults()
    {
        CloseKeyboard();

        infoToggle.isOn = DefaultInfo;
        volumeSlider.value = DefaultVolume;
        nameInput.SetTextWithoutNotify(DefaultName);

        PlayerPrefs.DeleteKey(KeyInfo);
        PlayerPrefs.DeleteKey(KeyVolume);
        PlayerPrefs.DeleteKey(KeyName);
        SetStatus("Значення скинуто");
    }

    // ---------- Застосування значень ----------

    private void ApplyInfo(bool on)
    {
        InfoCard.CardsEnabled = on;
        if (!on && InfoCard.Instance != null) InfoCard.Instance.Hide();
    }

    private void ApplyVolume(float v)
    {
        AudioListener.volume = v;
        if (volumeText != null) volumeText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}