using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    [Tooltip("Колір короткого спалаху при ударі")]
    public Color flashColor = Color.yellow;
    public float flashDuration = 0.2f;
    public float minForce = 2f; // слабкі дотики ігноруються

    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
            originalColor = rend.material.GetColor("_BaseColor");
    }

    void OnCollisionEnter(Collision collision)
    {
        float force = collision.relativeVelocity.magnitude;
        Debug.Log($"{name} зіткнувся з {collision.gameObject.name}, сила: {force:F2}");

        if (rend != null && force > minForce)
        {
            rend.material.SetColor("_BaseColor", flashColor);
            CancelInvoke(nameof(ResetColor));
            Invoke(nameof(ResetColor), flashDuration);
        }
    }

    void ResetColor()
    {
        if (rend != null)
            rend.material.SetColor("_BaseColor", originalColor);
    }
}