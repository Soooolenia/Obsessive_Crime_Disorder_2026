using UnityEngine;
using UnityEngine.InputSystem;

public class Rotator : MonoBehaviour
{
    private Cleaner cleaner;
    private Rotator rotator;
    public int targetRotation;

    [SerializeField] private int currentRotation;

    public bool playerNearby = false;
    public GameObject uiPrompt;
    public AudioSource rotate;

    private void Start()
    {
        uiPrompt.SetActive(false);
        cleaner = GetComponent<Cleaner>();
        rotator = GetComponent<Rotator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame == false)
        {
            // If R is not being pressed, don't run the rest of the code
            return;
        }

        if (playerNearby == false)
        {
            // If the player is not inside the trigger, don't run the rest of the code
            return;
        }

        Rotate();
    }
    
    private void Rotate()
    {
        gameObject.transform.Rotate(new Vector3(0, 60, 0));

        currentRotation += 60;
        currentRotation = (currentRotation + 360) % 360;

        rotate.Play();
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

    public bool IsAtTargetRotation()
    {
        return currentRotation == targetRotation;
    }
}
