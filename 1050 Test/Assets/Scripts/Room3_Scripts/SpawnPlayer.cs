using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public GameObject playerPrefab;

    public void Respawn()
    {
        Instantiate(playerPrefab, this.transform.position, this.transform.rotation);
    }
}
