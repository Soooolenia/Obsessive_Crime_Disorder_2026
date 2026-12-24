using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Player_Mechanics : MonoBehaviour
{
    public static Player_Mechanics instance;

    public bool ObjectInHand;
    public GameObject wandObject;
    
    public ParticleSystem wandParticles;
    public float wandParticlesDelay;

    public GameObject shakeCameraObject;
    public float shakeCameraDuration;

    public ParticleSystem memoryTriggerParticles;
    public float memoryTriggerDuration;

    public Volume memoryEffectVolume;
    public float memoryEffectVolumeTweenDuration;

    public float memoryTimeScale = 0.3f;

    private void Awake()
    {
        instance = this;
    }

    public void WandInHand()
    {
        wandObject.SetActive(true);
        StartCoroutine(RunPlayWandParticles());
    }

    IEnumerator RunPlayWandParticles()
    {
        yield return new WaitForSeconds(wandParticlesDelay);

        wandParticles.Play();
    }
    
    public void ShakeCamera()
    {
        StartCoroutine(RunShakeCamera());
    }

    IEnumerator RunShakeCamera()
    {
        shakeCameraObject.SetActive(true);

        yield return new WaitForSeconds(shakeCameraDuration);

        shakeCameraObject.SetActive(false);
    }

    public void MemoryTrigger()
    {
        StartCoroutine(RunMemoryTrigger());

    }

    IEnumerator RunMemoryTrigger()
    {
        memoryTriggerParticles.Play();

        DOTween.To(
            getter: () => memoryEffectVolume.weight,
            setter: (value) => memoryEffectVolume.weight = value,
            endValue: 1f,
            duration: memoryEffectVolumeTweenDuration);

        Time.timeScale = memoryTimeScale;

        yield return new WaitForSeconds(memoryTriggerDuration);

        memoryTriggerParticles.Stop();

        DOTween.To(
            getter: () => memoryEffectVolume.weight,
            setter: (value) => memoryEffectVolume.weight = value,
            endValue: 0f,
            duration: memoryEffectVolumeTweenDuration);

        Time.timeScale = 1f;
    }
}
