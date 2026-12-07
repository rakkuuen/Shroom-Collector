using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KIRU : MonoBehaviour
{

    public Transform Player;
    public float MoveSpeed = 5.0f;
    public float MinDist = 2.0f;
    public float MaxDist = 0.0f;

    public GameObject prefb;

    public float dD = 1.0f;

    private float tOS = 0.0f;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        transform.LookAt(Player);

        if (Vector3.Distance(transform.position, Player.position) >= MinDist)
        {

            transform.position += transform.forward * MoveSpeed * Time.deltaTime;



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
}