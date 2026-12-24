using UnityEngine;

public class signController : Interactable
{
    [SerializeField] private GameObject ui;
    public override void Interact()
    {
        ui.SetActive(true);
    }
}
