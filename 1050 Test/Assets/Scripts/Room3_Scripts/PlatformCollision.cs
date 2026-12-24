 using UnityEngine;

public class PlatformCollision : MonoBehaviour
 {

    [SerializeField] string playerTag = "Player";  //tag of our player
    [SerializeField] Transform platform;  // moving platform that we already have 

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals(playerTag))
        {
            var player = other.gameObject;

            //player.GetComponentInChildren<CharacterController>().enabled = false;
            player.transform.SetParent(platform);
            player.GetComponent<Rigidbody>().isKinematic = true;
            player.GetComponent<StarterAssets.FirstPersonController>().AttachToPlatform(platform);
            //player.GetComponentInChildren<CharacterController>().enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag.Equals(playerTag))
        {
            var player = other.gameObject;

            //player.GetComponentInChildren<CharacterController>().enabled = false;
            player.transform.SetParent(null);
            player.GetComponent<Rigidbody>().isKinematic = false;
            player.GetComponent<StarterAssets.FirstPersonController>().DetachFromPlatform();
            //player.GetComponentInChildren<CharacterController>().enabled = false;
        }
    }
 }
