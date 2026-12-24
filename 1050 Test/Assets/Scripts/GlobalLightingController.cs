using UnityEngine;

public class GlobalLightingController : MonoBehaviour
{
    [Range(0f, 8f)]
    public float newIntensity = 1f;
    public void Update()
    {
        RenderSettings.ambientIntensity = newIntensity;
    }
}
