/*using System;
using UnityEngine;

public class StandController : Interactable
{
    [SerializeField] private GameObject BlockedR2;
    [SerializeField] private GameObject BlockedR3;
    [SerializeField] private ParticleSystem particlesR2;
    [SerializeField] private ParticleSystem particlesR3;
    [SerializeField] private ParticleSystem Complete;
    [SerializeField] private GameObject r2Lights;
    [SerializeField] private GameObject mainLight;
    [SerializeField] private TornadoFX tornado;
    //[SerializeField] private GameObject globalLighting;
    private int maskIndex = 0;

    public override void Interact()
    {
        transform.GetChild(maskIndex).gameObject.SetActive(true);
        Player_Mechanics.instance.ObjectInHand = false;

        maskIndex++;

        if (maskIndex == 1)
        {
            BlockedR2.SetActive(false);
            particlesR2.Play();
            r2Lights.SetActive(true);
            mainLight.SetActive(false);
            //globalLighting.SetActive(false);
            RenderSettings.ambientIntensity = 0f;
            DynamicGI.UpdateEnvironment();
            tornado.SwitchToTornado(1);
        }

        if (maskIndex == 2)
        {
            BlockedR3.SetActive(false);
            particlesR3.Play();
            mainLight.SetActive(true);
            r2Lights.SetActive(false);
            //globalLighting.SetActive(true);
            RenderSettings.ambientIntensity = 1f;
            DynamicGI.UpdateEnvironment();
            tornado.SwitchToTornado(2);
        }

        if (maskIndex == 3)
        {
            Debug.Log("Game Complete!");
            Complete.Play();  
            GameManager.instance.EndGame();
            tornado.SwitchToTornado(3);
        }
    }

    public override bool CanInteract()
    {
        return Player_Mechanics.instance.ObjectInHand;
    }
}
*/