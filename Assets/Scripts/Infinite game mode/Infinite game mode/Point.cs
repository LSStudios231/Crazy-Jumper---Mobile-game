using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class Point : MonoBehaviour
{
    public GameObject gameObj;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            PlayerManagerInfinitePlayMode.numberOfPoints01++;
            PlayerPrefs.SetInt("NumberOfPoints", PlayerManagerInfinitePlayMode.numberOfPoints01);

            Destroy(gameObject);

        }

    }
}
