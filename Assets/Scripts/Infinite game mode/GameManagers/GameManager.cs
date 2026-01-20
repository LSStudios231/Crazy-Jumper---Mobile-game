using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject spawnObject;
    public GameObject[] spawnPlatforms;
    public float timer;
    public float timeBeetwenSpawns;

    
        // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer> timeBeetwenSpawns)
        {
            timer = 0;
            int randNum = Random.Range(0, 10);
            Instantiate(spawnObject, spawnPlatforms[randNum].transform.position, Quaternion.identity);
        }

        
    }
}
