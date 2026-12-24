using UnityEngine;

public class MemoryTrigger : MonoBehaviour
{
    public bool isTriggered = false;
    [SerializeField] private AudioSource memoryTrigger;

    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered) return;

        if (!other.CompareTag("Player")) return;

        Player_Mechanics playerMechanics = Player_Mechanics.instance;

        if (!playerMechanics.ObjectInHand) return;

        playerMechanics.MemoryTrigger();
        memoryTrigger.Play();

        isTriggered = true;
    }
}
