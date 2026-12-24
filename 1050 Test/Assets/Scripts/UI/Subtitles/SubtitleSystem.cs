using UnityEngine;
using TMPro;
using System.Collections;

[System.Serializable]
public class SubtitleElement
{
    public AudioClip dialogueAudio;
    public string subtitleText;
    public float lineLength;
    public bool playNextLine;
    public int nextLine;
}


public class SubtitleSystem : MonoBehaviour
{
    public static SubtitleSystem instance;
    public TextMeshProUGUI subtitleTextObject;
    public AudioSource dialogueSource;
    public SubtitleElement[] lines;

    private void Awake()
    {
        instance = this;
    }

    public void PlayLine(int lineIndex) 
    {
        subtitleTextObject.gameObject.SetActive(true);
        subtitleTextObject.text = lines[lineIndex].subtitleText;
        dialogueSource.clip = lines[lineIndex].dialogueAudio;
        dialogueSource.Play();

        StartCoroutine(WaitForLineEnd(lineIndex));
    }

    private IEnumerator WaitForLineEnd(int lineIndex)
    {

        yield return new WaitForSeconds(lines[lineIndex].lineLength);
        if (lines[lineIndex].playNextLine == true)
        {

            PlayLine(lines[lineIndex].nextLine);

        }
        else
        {
            subtitleTextObject.gameObject.SetActive(false);

        }
    }



}
