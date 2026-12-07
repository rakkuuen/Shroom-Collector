using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomburret : MonoBehaviour {

    public float mag = 100.0f;

    public float lif = 1.0f;



    // Use this for initialization
    void Start()
    {
        GetComponent<Rigidbody>().
            AddForce(mag * transform.forward);
        Destroy(gameObject, lif);
    }

    // Update is called once per frame
    void OnCollisionEnter()
    {
        Destroy(gameObject);
    }
}
