using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hotdogrotata : MonoBehaviour
{

    public float x, y, z;

    private int nop = 0;

    // Use this for initialization
    void Start()
    {
        Debug.Log("Number of pickups: " + nop);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(x, y, z);
    }

    //void OnCollisionEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Pick Uph"))
    //    {
    //        Destroy(gameObject);
    //        //other.gameObject.SetActive(false);
    //        ++nop;
    //        Debug.Log("Number of pickups: " + nop);
    //    }

    //}
}
