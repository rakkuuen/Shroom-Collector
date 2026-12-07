using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class choota : MonoBehaviour {

    public GameObject prefb;

    public float dD = 1.0f;

    private float tOS = 0.0f;

	
	// Update is called once per frame
	void Update ()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if(Time.time > tOS + dD)
            {
                Instantiate(prefb,
                            transform.position,
                            transform.rotation);


                tOS = Time.time;
            }
        }
	}
}
