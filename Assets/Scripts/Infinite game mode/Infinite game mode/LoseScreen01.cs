using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseScreen01 : MonoBehaviour
{
    private int currentSceneIndex;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        PlayerPrefs.SetInt("SavedScene", currentSceneIndex);
        SceneManager.LoadScene(58);
    }
}
