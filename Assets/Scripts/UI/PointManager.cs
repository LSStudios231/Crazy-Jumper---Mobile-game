using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PointManager : MonoBehaviour
{

    public static PointManager instance;
    public Text text;
    int score;
    // Start is called before the first frame update
    void Start()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public void ChangePoints(int pointValue)
    {
        score += pointValue;
        text.text = score.ToString();
    }
}
