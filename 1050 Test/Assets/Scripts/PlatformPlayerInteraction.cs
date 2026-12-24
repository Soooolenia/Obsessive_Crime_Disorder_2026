using UnityEngine;

public class PlatformPlayerInteraction : MonoBehaviour
{
    private GameObject _player;
    private bool _isPlayerOnPlatform = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_isPlayerOnPlatform) return; // Prevent multiple attachments if player is already on the platform
        if (other.gameObject.CompareTag("Player"))
        {
            _player = other.gameObject;
            _player.transform.SetParent(transform);
            _isPlayerOnPlatform = true;
        }
    }

    private void Update()
    {
        if (_player)
        {
            _player.GetComponentInChildren<CharacterController>().enabled = false;
            _player.transform.position = transform.position;
            _player.GetComponentInChildren<CharacterController>().enabled = true;
        }
    }

    public void DetachPlayer()
    {
        _player.transform.SetParent(null);
        _player = null;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _isPlayerOnPlatform = false;
        }
    }

}
