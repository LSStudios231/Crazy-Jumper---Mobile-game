using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueButton : MonoBehaviour
{
    public int sceneToContinue;

    public void ContinueGame()
    {
        SceneManager.LoadScene("Level1");
        sceneToContinue = PlayerPrefs.GetInt("SavedScene");

        
            SceneManager.LoadScene(sceneToContinue);
        
    }
}
