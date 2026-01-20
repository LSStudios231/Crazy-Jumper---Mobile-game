using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManagerInfinitePlayMode : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    int skinIndex01;
    public static Vector2 lastCheckPointPos01 = new Vector2(-3, 0);

    public static int numberOfPoints01;
    public Text pointsText01;

    public object VCam { get; private set; }

    private void Awake()
    {
        skinIndex01 = PlayerPrefs.GetInt("SelectedSkin", 0);
        GameObject player = Instantiate(playerPrefabs[skinIndex01], lastCheckPointPos01, Quaternion.identity);
        numberOfPoints01 = PlayerPrefs.GetInt("NumberOfPoints", 0);
        
        
        
        

    }
    void Update()
    {
        pointsText01.text = "Points: " + numberOfPoints01;

    }

}
