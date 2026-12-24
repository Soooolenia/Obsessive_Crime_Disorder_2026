using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Cleaner : MonoBehaviour
{
    private Cleaner cleaner;
    private Rotator rotator;
    public Animator animator;
    public GameObject uiPrompt;
    private bool hasBeenInteractedWith = false;
    private bool playerNearby = false;
    public AudioSource clean;

    private void Start()
    {
        uiPrompt.SetActive(false);
        cleaner = GetComponent<Cleaner>();
        rotator = GetComponent<Rotator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hasBeenInteractedWith == true)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame == false)
        {
            return;
        }

        if (playerNearby == false)
        {
            return;
        }

        Interact();
    }

    
    private void Interact()
    {
        animator.SetTrigger("interact");
        hasBeenInteractedWith = true;
        uiPrompt.SetActive(false);
        clean.Play();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(hasBeenInteractedWith == true) { return; }

        playerNearby = true;
        uiPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (hasBeenInteractedWith == true) { return; }

        playerNearby = false;
        uiPrompt.SetActive(false);
    }

    public bool IsClean()
    {
        return hasBeenInteractedWith;
    }
}
