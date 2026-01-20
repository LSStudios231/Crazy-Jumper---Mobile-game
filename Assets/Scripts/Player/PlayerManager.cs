using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    int skinIndex;
    public static Vector2 lastCheckPointPos = new Vector2(-3, 0);

    public static int numberOfUnlocks;
    public Text unlocksText;

    public object VCam { get; private set; }

    private void Awake()
    {
        skinIndex = PlayerPrefs.GetInt("SelectedSkin", 0);
        GameObject player = Instantiate(playerPrefabs[skinIndex], lastCheckPointPos, Quaternion.identity);
        numberOfUnlocks = PlayerPrefs.GetInt("NumberOfUnlocks", 0);
        
       
      
    }
    void Update()
    {
        unlocksText.text = "Unlocks: " + numberOfUnlocks;

    }

}
