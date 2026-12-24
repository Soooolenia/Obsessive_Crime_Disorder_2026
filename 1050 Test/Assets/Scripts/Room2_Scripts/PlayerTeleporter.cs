using UnityEngine;

public class PlayerTeleporter : Interactable
{
    public Transform teleportDestination;

    public override void Interact()
    {
        base.Interact();

        GameObject player = Player_Mechanics.instance.gameObject;

        player.GetComponentInChildren<CharacterController>().enabled = false;
        player.transform.position = teleportDestination.position;
        player.GetComponentInChildren<CharacterController>().enabled = true;
    }
}
