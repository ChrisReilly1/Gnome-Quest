using UnityEngine;

public class Pumpkin : MonoBehaviour
{

 public Animator pumpkinAnim;
 //public Animation pumpkinAnimation = myAnimator ["Pumpkin"];

    //Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pumpkinAnim = GetComponent<Animator>();
        //pumpkinAnimation = pumpkinAnim.GetComponent<Animation>();
    }
        
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
        if (pumpkinAnim.GetBool("OnClick"))
        {

         //pumpkinAnimation = pumpkinAnim.GetComponent<Animation>();
         //pumpkinAnimation["Pumpkin"].speed = -1;

         pumpkinAnim.SetBool("OnClick", false);  

        }
        else 
        {
            pumpkinAnim.SetBool("OnClick", true); 
        }
        }
    }


}
