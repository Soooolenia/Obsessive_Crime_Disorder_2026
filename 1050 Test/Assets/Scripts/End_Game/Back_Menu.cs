using UnityEngine;
using UnityEngine.SceneManagement;

public class Back_Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        SceneManager.LoadScene("Game_Jam_UI_Scene");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
