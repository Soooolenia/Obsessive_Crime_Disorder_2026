using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collisioninfo)
    {
        if (collisioninfo.collider.name == "End")
        {
            Object.FindAnyObjectByType<G_Manager>().EndGame();
        }
    }
}
