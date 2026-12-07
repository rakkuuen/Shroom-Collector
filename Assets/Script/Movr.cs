using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movr : MonoBehaviour {

    public float speed = 10.0f;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update ()
    {
        float h = Input.GetAxis("Horizontal")*speed * Time.deltaTime;
        float v = Input.GetAxis("Vertical")*speed * Time.deltaTime;

        transform.Translate(h, 0, v);
	}
}
