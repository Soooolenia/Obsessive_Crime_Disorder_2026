using UnityEngine;

public class End_Menu_Trigger : MonoBehaviour
{
    public G_Manager gameManagerEnd;
    private void OnTriggerEnter(Collider other)
    {
        gameManagerEnd.EndCredits();
    }
}