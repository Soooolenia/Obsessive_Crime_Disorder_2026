using UnityEngine;
using UnityEngine.SceneManagement;

public class G_Manager : MonoBehaviour
{
    bool gameHasEnded = false;

    public void CompleteLevel()
    {
        Debug.Log("Level Complete!");
        SceneManager.LoadScene("End_Game");
    }
    public void EndGame()
    {
        if (gameHasEnded == false)
        {
            gameHasEnded = true;
    
        }

        
    }
    public void EndCredits()
    {
        Debug.Log("end the game");
       
    }
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
