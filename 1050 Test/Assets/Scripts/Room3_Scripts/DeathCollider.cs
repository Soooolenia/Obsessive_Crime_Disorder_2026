using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class DeathCollider : MonoBehaviour
{
    [SerializeField] private GameObject respawnPoint;

    /*private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player hit the collider");
            collision.gameObject.transform.position = respawnPoint.transform.position;
        }
    }*/

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.GetComponentInChildren<CharacterController>().enabled = false; // Disable the CharacterController to prevent physics issues during teleportation
            other.gameObject.transform.position = respawnPoint.transform.position;
            other.GetComponentInChildren<CharacterController>().enabled = true; // Re-enable the CharacterController after teleportation
        }

        else Debug.Log("Trigger detected with: " + other.gameObject.name);
    }
}

