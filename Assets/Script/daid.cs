using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class daid : MonoBehaviour
{

    public string Death;

    void OnCollisionEnter(Collision col)
    {

        if (col.gameObject.name == "Me")
        {
            SceneManager.LoadScene(Death);
        }
    }
}
