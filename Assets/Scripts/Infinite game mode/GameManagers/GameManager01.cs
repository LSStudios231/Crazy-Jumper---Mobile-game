using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager01 : MonoBehaviour
{
    public GameObject spawnObject;
    public GameObject[] spawnPlatforms;
    public float timer;
    public float timeBeetwenSpawns;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > timeBeetwenSpawns)
        {
            timer = 0;
            int randNum = Random.Range(0, 10);
            Instantiate(spawnObject, spawnPlatforms[randNum].transform.position, Quaternion.identity);
        }

        
    }
}
