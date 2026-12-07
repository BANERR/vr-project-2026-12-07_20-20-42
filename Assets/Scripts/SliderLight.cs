using UnityEngine;

public class SliderLight : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float maxIntensity = 3f;

    public void SetValue(float v)
    {
        if (targetLight != null) targetLight.intensity = v * maxIntensity;
    }
}