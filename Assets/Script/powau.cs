using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powau : MonoBehaviour
{

    public Transform me;

    void Start()
    {
        me.GetComponent<BOmChoota>().enabled = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pick Uph"))
        {
            me.GetComponent<BOmChoota>().enabled = true;
        }
    }
}