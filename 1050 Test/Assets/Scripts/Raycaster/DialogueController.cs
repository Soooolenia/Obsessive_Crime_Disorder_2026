using UnityEngine;

public class DialogueController : Interactable
{
    [SerializeField] private GameObject broken;
    [SerializeField] private GameObject unbroken;
    [SerializeField] private CrystalMain crystalMain;
    [SerializeField] private GameObject pLight;

    private bool isInteracted = false;

    public override void Interact()
    {
        if (isInteracted) return; // Exit if already used

        // Visual swap
        unbroken.SetActive(true);
        broken.SetActive(false);
        pLight.SetActive(true);
        Debug.Log("Fixed, one light on");
        //Add Code here!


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
