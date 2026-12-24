using UnityEngine;
using UnityEngine.SceneManagement;

public class Cursor_Toggle : MonoBehaviour
{
    public GameObject Start;
    public GameObject Music;
    public GameObject Quit;
    public void OnStartClick()
    {
        SceneManager.LoadScene("Main_Game");
    }
    public void OnExitClick()
    {
        Application.Quit();

    }

    
    void Update()
    {
       
    }
}
