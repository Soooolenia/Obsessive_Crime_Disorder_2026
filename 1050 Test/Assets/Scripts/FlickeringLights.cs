using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class FlickeringLights : MonoBehaviour
{
    [SerializeField] Light spotLight;

    [SerializeField] float maxIntensity = 2f;
    [SerializeField] float maxOnTime = 5f;
    [SerializeField] float maxOffTime = 0.5f;
    [SerializeField] float minOnTime = 1f;
    [SerializeField] float minOffTime = 0.1f;

    float randomOntime = 5f;
    float randomOffTime = 0.1f;

    bool isLightOn = true;
    float currentTime = 0;

    private void Start()
    {
        spotLight.intensity = maxIntensity;

        randomOffTime = maxOffTime;
        randomOntime = maxOnTime;
    }

    private void Update()
    {
        currentTime += Time.deltaTime;
        SimpleFlicker();
    }

    private void SimpleFlicker()
    {
        if (isLightOn)
        {
            if (currentTime >= randomOntime)
            {
                randomOffTime = Random.Range(minOffTime, maxOffTime);
            }
        }

        else
        {
            if (currentTime >= randomOffTime)
            {
                randomOntime = Random.Range(minOnTime, maxOnTime);
            }
        }
    }

    private void ToggleLight()
    {
        currentTime = 0;
        isLightOn = !isLightOn;

        spotLight.intensity = isLightOn ? maxIntensity : 0;
        
    }
}
