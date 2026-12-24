using UnityEngine;

public class TornadoFX : MonoBehaviour
{
    public ParticleSystem pulseEffect;
    public GameObject[] tornados;

    private void Start()
    {
        for(int i = 0;  i < tornados.Length; i++)
        {
            if(i == 0)
            {
                tornados[i].SetActive(true);
            }
            else
            {
                tornados[i].SetActive(false);
            }
        }
    }

    public void SwitchToTornado(int tornadoNumber)
    {
        pulseEffect.Play();

        for(int i = 0; i < tornados.Length; i++)
        {
            if(tornadoNumber == i)
            {
                tornados[i].SetActive(true);
            }
            else
            {
                tornados[i].SetActive(false);
            }
        }
    }
}
