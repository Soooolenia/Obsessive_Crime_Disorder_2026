using UnityEngine;

public class PlayLineOnTrigger : MonoBehaviour
{
    public int lineIndex;
    public bool oneShot = true;
    private bool alreadyPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyPlayed == true && oneShot == true)
        {
            return;
        }
        if (other.CompareTag("Player"))
        {
            SubtitleSystem.instance.PlayLine(lineIndex);
            alreadyPlayed = true;
        }
    }
}
