using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public int sceneToContinue;
    // Start is called before the first frame update
    public void StartGame()
    {
        SceneManager.LoadScene(2);
        sceneToContinue = PlayerPrefs.GetInt("SavedScene");

        if (sceneToContinue <= 2)
            SceneManager.LoadScene(sceneToContinue);
        else
            return;
    }

    
}
