using UnityEngine;
using UnityEngine.Events;

public class CubeZoneStep : MonoBehaviour
{
    [SerializeField] private GameObject cube;
    public UnityEvent<bool> onChanged;

    private void OnTriggerEnter(Collider other)
    {
        if (IsCube(other)) onChanged?.Invoke(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsCube(other)) onChanged?.Invoke(false);
    }

    private bool IsCube(Collider c)
    {
        return c.gameObject == cube || c.transform.IsChildOf(cube.transform);
    }
}