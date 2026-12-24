using UnityEngine;
using UnityEngine.InputSystem;

public class RotatorMirror : MonoBehaviour
{
    private Cleaner cleaner;
    private Rotator rotator;
    private RotatorMirror rotatorM;
    public int targetRotation;

    [SerializeField] private int currentRotation;

    public bool playerNearby = false;
    public GameObject uiPrompt;
    public AudioSource rotate_M;

    private void Start()
    {
        uiPrompt.SetActive(false);
        cleaner = GetComponent<Cleaner>();
        rotator = GetComponent<Rotator>();
        rotatorM = GetComponent<RotatorMirror>();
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

        RotateMirror();
    }

    private void RotateMirror()
    {
        gameObject.transform.Rotate(new Vector3(60, 0, 0));

        currentRotation += 60;
        currentRotation = (currentRotation + 360) % 360;

        rotate_M.Play();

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

    //public bool IsAtTargetRotation()
    //{
    //    return Mathf.RoundToInt(gameObject.transform.eulerAngles.x) == targetRotation;
    //}

    public bool IsAtTargetRotationM()
    {
        return currentRotation == targetRotation;
    }
}

