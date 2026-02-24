using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovementScript : MonoBehaviour
{

    bool isGrounded = true;
    public Rigidbody rb;
    public float thrust = 200;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision other) {
        isGrounded = true;
    }

    // Update is called once per frame
    void FixedUpdate ()
    {
        

        //The player walks forward//
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate (0,0,0.05f);
        }

//The player moves back
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate (0,0,-0.05f);
        }

//The player jumps//
        if(Input.GetKey(KeyCode.Space)&& isGrounded == true)
        {
                rb.AddForce(transform.up * thrust);
                isGrounded = false;
        }

    //The player rotates right//
         if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate (0,1,0);
        }

    //The player rotates left
         if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate (0,-1,0);
        }
    }
}