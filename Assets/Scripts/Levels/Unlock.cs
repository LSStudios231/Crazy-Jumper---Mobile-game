using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class Unlock : MonoBehaviour
{
    public GameObject gameObj;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            PlayerManager.numberOfUnlocks++;
            PlayerPrefs.SetInt("NumberOfUnlocks", PlayerManager.numberOfUnlocks);

            Destroy(this.gameObject);

            

        }
    }

}
