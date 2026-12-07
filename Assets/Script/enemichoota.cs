using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemichoota : MonoBehaviour{


    public GameObject prefb;

    public float dD = 1.0f;

    private float tOS = 0.0f;

    public Transform Player;

    public float MaxDist = 0.0f;


    void Update()
    {
        if (Vector3.Distance(transform.position, Player.position) <= MaxDist)
        {
            //Here Call any function U want Like Shoot at here or something
            if (Time.time > tOS + dD)
            {
                Instantiate(prefb,
                            transform.position,
                            transform.rotation);


                tOS = Time.time;
            }
        }
    }
}