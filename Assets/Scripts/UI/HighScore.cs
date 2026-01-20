using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HighScore : MonoBehaviour
{
    public Text HighScore01;

    // Update is called once per frame
    void Start()
    {
        HighScore01.text = PlayerPrefs.GetInt("HighScore").ToString();
        
    }
}
