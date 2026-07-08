using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 20f;
    public float rotationSpeed = 200f;
    public float jumpForce = 6f;

    private Rigidbody rb;
    private bool isGrounded;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float vMove = Input.GetAxis("Vertical");
        float hMove = Input.GetAxis("Horizontal");

        if (transform.position.z >= 250)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 250);
        }
        if (transform.position.z <= 50)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 50);
        }
        if (transform.position.x >= 250)
        {
            transform.position = new Vector3(250, transform.position.y, transform.position.x);
        }
        if (transform.position.x <= 50)
        {
            transform.position = new Vector3(50, transform.position.y, transform.position.x);
        }




        Vector3 move = transform.forward * vMove * speed;

        Vector3 velocity = rb.velocity;
        velocity.x = move.x;
        velocity.z = move.z;
        rb.velocity = velocity;

       
        transform.Rotate(0, hMove * rotationSpeed * Time.deltaTime, 0);

        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Reset
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = new Vector3(0, 2, 0);
            transform.rotation = Quaternion.identity;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            isGrounded = false;
        }
    }
}
