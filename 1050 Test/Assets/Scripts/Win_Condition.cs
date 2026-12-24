using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Win_Condition : MonoBehaviour
{
    private ItemSlot[] allSlots;
    private bool gameFinished = false;

    void Start()
    {
        // Find every object in the scene that has the ItemSlot script
        allSlots = Object.FindObjectsByType<ItemSlot>(FindObjectsSortMode.None);
        Debug.Log($"GameManager: Monitoring {allSlots.Length} items.");
    }

    void Update()
    {
        // If we already finished, stop checking to save performance
        if (gameFinished) return;

        if (CheckAllConditions())
        {
            OnGameComplete();
        }
    }

    private bool CheckAllConditions()
    {
        // If there are no slots, we technically aren't finished
        if (allSlots.Length == 0) return false;

        foreach (ItemSlot slot in allSlots)
        {
            // If even ONE item is not ready, the whole check returns false
            if (!slot.IsComplete())
            {
                return false;
            }
        }

        // If the loop finishes without returning false, everything is complete!
        return true;
    }

    private void OnGameComplete()
    {
        gameFinished = true;
        SceneManager.LoadScene("End_Game");

        // You could trigger a UI screen or move to the next level here
    }
}