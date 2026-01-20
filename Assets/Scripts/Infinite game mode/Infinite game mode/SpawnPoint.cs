using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    public float acceleration;
    public float currentSpeed = 0;
    public float currentForewardDirection = 1;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
     
        transform.Translate(Vector2.right * Time.deltaTime * speed);
    }
}
