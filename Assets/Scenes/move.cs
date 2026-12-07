using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{

    public GameObject fuck;
    private Vector3 moo;



    void Update()
    {
        moo = new Vector3(fuck.transform.position.x, fuck.transform.position.y + 550, fuck.transform.position.z);

        gameObject.transform.position = moo;

    }
    // Use this for initialization

}

