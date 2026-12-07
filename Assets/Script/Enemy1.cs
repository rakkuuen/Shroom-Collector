using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy1 : MonoBehaviour {

    private float nos = 5;

    private float i = 0;

	// Use this for initialization
	void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "boomboom")
        {
            ++i;
        }

        //Destroy(gameObject);
        if (collision.gameObject.tag == "bigboomboom")
        {
            i += 5;
        }
        if (i >= nos)
        {
            Destroy(gameObject);
        }
	}
	
}
