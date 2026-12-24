using UnityEngine;

public class CrystalController : Interactable
{
    [SerializeField] private GameObject broken;
    [SerializeField] private GameObject unbroken;
    [SerializeField] private CrystalMain crystalMain;
    [SerializeField] private GameObject pLight;
    [SerializeField] private CameraShake cameraShake;

    private bool isInteracted = false;

    public override void Interact()
    {
        if (isInteracted) return; // Exit if already used

        // Visual swap
        unbroken.SetActive(true);
        broken.SetActive(false);
        pLight.SetActive(true);
        Debug.Log("Fixed, one light on");
        cameraShake.test();
        StartCoroutine(cameraShake.Shake(.1f, .2f));

        // Report to the main script
        if (crystalMain != null)
        {
            crystalMain.AddCrystalCount();
            isInteracted = true;
        }
        else
        {
            Debug.LogError("CrystalMain reference missing on " + gameObject.name);
        }
    }
}