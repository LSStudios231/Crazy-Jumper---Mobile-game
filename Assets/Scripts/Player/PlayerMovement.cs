
using System.Diagnostics;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D Body;
    private float JumpForce = 350f;
    public float playerSpeed;
    public float moveSpeed = 5f;
    private Vector2 playerDirection;
    float speed = 4;

  
    


    private void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        
    }

    private void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed);

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)

            Body.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Force);

      

    }

    void OnAnimatorMove()
    {
        Animator animator = GetComponent<Animator>();

        if (animator)
        {
            Vector3 newPosition = transform.position;
            newPosition.z += animator.GetFloat("Runspeed") * Time.deltaTime;
            transform.position = newPosition;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Point"))
        {
            Destroy(other.gameObject);
        }
    }
}











