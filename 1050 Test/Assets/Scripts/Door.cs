using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    public Animator doorAnim;
    public AudioSource doorOpen;
    public AudioSource doorClose;
    public bool doorIsOpen = false;
    public bool playerNearby = false;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (playerNearby == false)
            {
                return;
            }

            if (doorIsOpen == false)
            {
                doorAnim.SetTrigger("Open");
                doorIsOpen = true;
                doorOpen.Play();

            }
            else
            {
                doorAnim.SetTrigger("Close");
                doorIsOpen = false;
                doorClose.Play();
            }

        }
    }
    private void OnTriggerEnter(Collider other)
    {
        playerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        playerNearby = false;
    }
}