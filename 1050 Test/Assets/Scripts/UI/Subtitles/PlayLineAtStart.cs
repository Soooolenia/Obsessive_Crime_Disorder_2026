using UnityEngine;

public class PlayLineAtStart : MonoBehaviour
{
    public int lineIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SubtitleSystem.instance.PlayLine(lineIndex);
    }

    
}
