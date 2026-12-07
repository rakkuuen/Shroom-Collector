using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aud : MonoBehaviour {

    public AudioClip moo;

    public AudioClip moo2;

    // Update is called once per frame
    void Update () {
        if (Input.GetButtonDown("Fire1"))
        {
            GetComponent<AudioSource>().PlayOneShot(moo);
        }
    //    if (Input.GetButtonDown("Fire2"))
    //    {
    //        GetComponent<AudioSource>().PlayOneShot(moo2);
    //    }
    }
}
