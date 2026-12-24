using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FullScreenImageToggle : MonoBehaviour
{
    [SerializeField] private Image fullScreenImage;
    public AudioSource pull;


    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            fullScreenImage.enabled = !fullScreenImage.enabled;
            Debug.Log("pull noises");
            pull.Play();
            
        }
    }
}


