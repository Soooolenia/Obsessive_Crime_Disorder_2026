using UnityEngine;
using UnityEngine.InputSystem;

public class Wand_Mechanics : MonoBehaviour
{
    public bool playerNearby;
    public GameObject uiPrompt;
    [SerializeField] private InteractRaycast interactRaycast;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //take = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_Mechanics>();
        //take = FindAnyObjectByType<Player_Mechanics>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame == false)
        {
            // If E is not being pressed, don't run the rest of the code
            return;
        }

        if (playerNearby == false)
        {
            // If the player is not inside the trigger, don't run the rest of the code
            return;
        }

        Pickup();
    }
    private void OnTriggerEnter(Collider other)
    {

        playerNearby = true;
        uiPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        playerNearby = false;
        uiPrompt.SetActive(false);
    }

    private void Pickup()
    {
        uiPrompt.SetActive(false);
        gameObject.SetActive(false);
        Player_Mechanics.instance.WandInHand();
        interactRaycast.enabled = true;
    }
}
