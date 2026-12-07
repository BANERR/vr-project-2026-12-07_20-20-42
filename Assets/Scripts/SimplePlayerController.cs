using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Налаштування руху")]
    [Tooltip("Швидкість переміщення об'єкта")]
    public float moveSpeed = 5.0f;

    [Tooltip("Швидкість повороту клавішами Q та E")]
    public float rotationSpeed = 100.0f;

    private Rigidbody rb;
    private Vector3 inputDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // щоб гравець не перекидався при зіткненнях
        rb.interpolation = RigidbodyInterpolation.Interpolate; // плавний рух
    }

    void Update()
    {
        // Зчитуємо ввід в Update
        float moveHorizontal = Input.GetAxis("Horizontal"); // A/D
        float moveVertical = Input.GetAxis("Vertical");     // W/S

        // ClampMagnitude: по діагоналі швидкість не більша, ніж по прямій
        inputDirection = Vector3.ClampMagnitude(new Vector3(moveHorizontal, 0f, moveVertical), 1f);

        // Поворот клавішами Q та E
        if (Input.GetKey(KeyCode.Q))
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.E))
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        Vector3 worldMove = transform.TransformDirection(inputDirection) * moveSpeed;
        rb.linearVelocity = new Vector3(worldMove.x, rb.linearVelocity.y, worldMove.z);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Гравець зіткнувся з: " + collision.gameObject.name);
    }
}