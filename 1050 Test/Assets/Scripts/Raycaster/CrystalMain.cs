using UnityEngine;

public class CrystalMain : Interactable
{
    [SerializeField] private GameObject fog;
    [SerializeField] private int targetCount = 5; // How many crystals to clear fog?

    private int currentFogIndex = 0;

    // Public method for crystals to call
    public void AddCrystalCount()
    {
        currentFogIndex++;
        Debug.Log($"Crystals activated: {currentFogIndex}/{targetCount}");

        if (currentFogIndex >= targetCount)
        {
            ClearFog();
        }
    }

    private void ClearFog()
    {
        if (fog != null)
        {
            fog.SetActive(false);
            Debug.Log("Fog cleared!");
        }
    }
}
