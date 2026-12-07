using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySAUSAGE : MonoBehaviour
{

    private float nos = 10;

    private float i = 0;

    // Use this for initialization
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "boomboom")
        {
            ++i;
        }
        if (collision.gameObject.tag == "bigboomboom")
        {
            i += 5;
        }

        //Destroy(gameObject);

        if (i >= nos)
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.name == "Me")
        {
            SceneManager.LoadScene("ded");
        }
    }
}

