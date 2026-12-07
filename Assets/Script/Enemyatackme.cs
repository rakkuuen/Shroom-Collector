using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Enemyatackme : MonoBehaviour {

    private float nos = 5;
    private float i = 0;
    public Image poo;
    public AudioClip moo;



    // Use this for initialization
    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "enboomboom")
        {

            poo.fillAmount -= 0.2f;
            ++i;
            GetComponent<AudioSource>().PlayOneShot(moo);

        }

        //Destroy(gameObject);

        if (i >= nos)
        {
            SceneManager.LoadScene("ded");
        }
        
    }

}
