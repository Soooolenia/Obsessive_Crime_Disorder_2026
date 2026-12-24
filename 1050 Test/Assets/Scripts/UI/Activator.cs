using UnityEngine;

public class Activator : MonoBehaviour
{
    public void ToggleOnOff(GameObject target)
    {
        target.SetActive(!target.activeSelf);
        
    }
}
