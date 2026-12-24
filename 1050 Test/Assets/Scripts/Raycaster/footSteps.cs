using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

public class footSteps : MonoBehaviour
{
    [SerializeField] private AudioSource footsteps;
    private void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
        {
            footsteps.enabled = true;
        }
        if (Keyboard.current.wKey.wasReleasedThisFrame || Keyboard.current.aKey.wasReleasedThisFrame || Keyboard.current.sKey.wasReleasedThisFrame || Keyboard.current.dKey.wasReleasedThisFrame)
        {
            footsteps.enabled = false;
        }
    }
}
