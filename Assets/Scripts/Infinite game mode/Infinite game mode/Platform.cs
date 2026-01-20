using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Platform : MonoBehaviour
{
    public float playerSpeed;
    public float moveSpeed = 5f;
    private Vector2 playerDirection;
    float speed = 4;
    private Rigidbody2D rb;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed);
    }
}
