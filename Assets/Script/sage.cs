using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sage : MonoBehaviour
{
    public GameObject wayPoint;

    private Vector3 wayPointPos;

    public Transform Player;
    
    private float speed = 2.0f;

    public float MaxDist = 0.0f;

    private float tOS = 0.0f;

    public GameObject prefb;



    void Start()
    {        
        wayPoint = GameObject.Find("wayPoint");
    }

    void Update()
    {
        //Look at player
        transform.LookAt(Player);

        //Locate player based of start point
        wayPointPos = new Vector3(wayPoint.transform.position.x, transform.position.y, wayPoint.transform.position.z);


        //Follow player
        transform.position = Vector3.MoveTowards(transform.position, wayPointPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, Player.position) <= MaxDist)
        {

        }
    }
    
}



