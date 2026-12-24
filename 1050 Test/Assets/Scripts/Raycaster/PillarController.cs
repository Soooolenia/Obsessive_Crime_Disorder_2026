/*using UnityEngine;

public class PillarController : Interactable
{
    [SerializeField] private GameObject[] brokenPillars;
    [SerializeField] private GameObject uprightPillar;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private AudioSource pillarFix;
    public override void Interact()
    {
        foreach (GameObject brokenPillar in brokenPillars)
        {
            brokenPillar.SetActive(false);
        }

        uprightPillar.SetActive(true);
        particles.Play();
        pillarFix.Play();

    }
}
*/