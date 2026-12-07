using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigsou : MonoBehaviour {


    public AudioClip mySound;

    private GameObject myLight;

    // Use this for initialization
    void Start()
    {
        //myLight.SetActive(false);
        myLight = GameObject.Find("Directional Light")/*.SetActive(false)*/;
        myLight.SetActive(false);
    }

    private void OnTriggerEnter (Collider other)
    {
        print("Something went through trigger");


        AudioSource.PlayClipAtPoint(mySound, transform.position);

        //GameObject.Find("Directional Light").SetActive(true);
        //myLight = transform.Find("Directional Light").gameObject;
        myLight.SetActive(true);


        // What wen through
        print(other.name + " came out");

    }

    private void OnTriggerExit(Collider other)
    {
        print("Something went through trigger");


        //GameObject.Find("Directional Light").SetActive(true);
        //myLight = transform.Find("Directional Light").gameObject;
        myLight.SetActive(false);


    }
}
