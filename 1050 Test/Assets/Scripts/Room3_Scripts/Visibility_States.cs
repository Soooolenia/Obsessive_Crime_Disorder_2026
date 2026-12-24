using UnityEngine;

public class Visibility_States : Interactable
{
    public GameObject brokenState;
    public GameObject fixedState;

    public override void Interact()
    {
        brokenState.SetActive(false);
        fixedState.SetActive(true);
    }
    
}