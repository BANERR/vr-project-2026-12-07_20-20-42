using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [Header("Посилання")]
    [Tooltip("Об'єкт гравця, який повертається по горизонталі")]
    public Transform playerBody;

    [Header("Налаштування")]
    [Tooltip("Чутливість миші")]
    public float mouseSensitivity = 2.0f;

    [Tooltip("Обмеження нахилу вгору/вниз (градуси)")]
    public float minPitch = -80f;
    public float maxPitch = 80f;

    private float pitch = 0f;

    void Start()
    {
        // Якщо посилання не задано, беремо батьківський об'єкт
        if (playerBody == null && transform.parent != null)
            playerBody = transform.parent;

        LockCursor(true);
    }

    void Update()
    {
        // Esc: відпустити курсор, клік у вікні Game: захопити знову
        if (Input.GetKeyDown(KeyCode.Escape))
            LockCursor(false);
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            LockCursor(true);

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Рух миші (вже не залежить від частоти кадрів, Time.deltaTime не потрібен)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Нахил камери вгору/вниз з обмеженням
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Поворот тіла гравця вліво/вправо
        if (playerBody != null)
            playerBody.Rotate(Vector3.up * mouseX);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}