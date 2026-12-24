using UnityEngine;
using static UnityEngine.ParticleSystem;

public class MaskController : Interactable
{
    public override void Interact()
    {
        gameObject.SetActive(false);
        Player_Mechanics.instance.ObjectInHand = true;
        Player_Mechanics.instance.ShakeCamera();
    }
}
