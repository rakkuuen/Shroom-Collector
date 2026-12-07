using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BOmChoota : MonoBehaviour
{

    public GameObject prefb;

    public GameObject fuck;

    public AudioClip moo2;

    public float dD = 1.0f;

    private float tOS = 0.0f;

    private float gboi = 1.0f;

    private float b = 0.0f;



    //void OnCollisionEnter(Collision col)
    //{
    //    if (col.gameObject.name == "fuck you mum")
    //    {
    //        prefb.SetActive(true); 
    //    }
    //}
    void Update()
    {
        if(Input.GetButtonDown("Fire2"))


                if (Time.time > tOS + dD)
        {
            Instantiate(prefb,
                    transform.position,
                    transform.rotation);


            tOS = Time.time;

            GetComponent<AudioSource>().PlayOneShot(moo2);

            }

        
    }
           

}
           
    

