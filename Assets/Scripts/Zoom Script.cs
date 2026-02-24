using UnityEngine;

public class ZoomScript : MonoBehaviour
{

    float zOffSet = 0;
    float yOffSet = 0;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        Input.GetAxis("Mouse ScrollWheel");
        zOffSet = Input.GetAxis("Mouse ScrollWheel");
        yOffSet = Input.GetAxis("Mouse ScrollWheel");

        //The camera zooms in
        if(zOffSet > 2)
        {
            zOffSet = Input.GetAxis("Mouse ScrollWheel");
            transform.Translate (0, 0, -zOffSet);
        
        }
        

        //The camera zooms out
        if(zOffSet < 2)
        {
            zOffSet = Input.GetAxis("Mouse ScrollWheel");
            transform.Translate (0, 0, zOffSet);
        }
    }
}
