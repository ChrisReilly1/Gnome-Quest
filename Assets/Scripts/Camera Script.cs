using UnityEngine;

public class CameraScript : MonoBehaviour
{

    public float thrust = 200;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate ()
    {
        
    //The camera rotates right
         if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate (0,-1,0);
        }

    //The camera rotates left
         if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate (0,1,0);
        }
    }
}