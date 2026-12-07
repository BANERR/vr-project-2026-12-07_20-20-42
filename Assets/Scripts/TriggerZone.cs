using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        SetColor(Color.red);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{other.name} увійшов у зону {name}");
        if (other.CompareTag("Player"))
            SetColor(Color.green);
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"{other.name} вийшов із зони {name}");
        if (other.CompareTag("Player"))
            SetColor(Color.red);
    }

    void SetColor(Color c)
    {
        if (rend != null)
            rend.material.SetColor("_BaseColor", c);
    }
}