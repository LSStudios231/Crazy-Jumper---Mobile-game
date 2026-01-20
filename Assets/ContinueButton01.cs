using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueButton01 : MonoBehaviour
{
    private int sceneToContinue;
    // Start is called before the first frame update
    public void continueGame()
    {
        sceneToContinue = PlayerPrefs.GetInt("SavedScene");

        if(sceneToContinue != 0)
        {
            SceneManager.LoadScene(sceneToContinue);
            
        }
        else
            return;
    }
}
