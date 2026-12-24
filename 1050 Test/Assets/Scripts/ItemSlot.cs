using UnityEngine;

public class ItemSlot : MonoBehaviour
{
    private Cleaner cleaner;
    private Rotator rotator;
    private RotatorMirror mirror;

    private void Awake()
    {
        cleaner = GetComponent<Cleaner>();
        rotator = GetComponent<Rotator>();
        mirror = GetComponent<RotatorMirror>();
    }

    public bool IsComplete()
    {
        // 1. Check Cleaning (if a Cleaner script exists)
        if (cleaner != null && !cleaner.IsClean()) 
            return false;

        // 2. Check Standard Rotation (if a Rotator script exists)
        if (rotator != null && !rotator.IsAtTargetRotation()) 
            return false;

        // 3. Check Mirror Rotation (if a RotatorMirror script exists)
        if (mirror != null && !mirror.IsAtTargetRotationM()) 
            return false;

        // If we got here, it means whatever scripts were present are all satisfied!
        return true;
    }
}
