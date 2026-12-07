using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using UnityEngine.UI;


public class PauseGame : MonoBehaviour {

    public Transform canvas;
    public Transform canvas2;
    public Transform Player;
    public Transform hotro;
    public Transform bps;
    public Transform ebps;
    public GameObject[] ro;




    void Update ()
    {
        //Get button to active the Pause Menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        }
	}

    public void Pause()
    {
        if (canvas.gameObject.activeInHierarchy == false)
        {
            canvas.gameObject.SetActive(true); 

            canvas2.gameObject.SetActive(false);

            ro = GameObject.FindGameObjectsWithTag("Pick Up");
            for (int i = 0; i < ro.Length; i++)
            {
                ro[i].GetComponent<Rotata>().enabled = false;
            }

            Cursor.visible = true;

            Time.timeScale = 0;

            Player.GetComponent<FirstPersonController>().enabled = false;

            bps.gameObject.SetActive(false);

            ebps.gameObject.SetActive(false);

            hotro.GetComponent<hotdogrotata>().enabled = false;

            AudioListener.volume = 0;
        }
        else
        {
            canvas.gameObject.SetActive(false);

            canvas2.gameObject.SetActive(true);

            Cursor.visible = false;

            Time.timeScale = 1;

            Player.GetComponent<FirstPersonController>().enabled = true;

            for (int i = 0; i < ro.Length; i++)
            {
                ro[i].GetComponent<Rotata>().enabled = true;
            }

            bps.gameObject.SetActive(true);

            ebps.gameObject.SetActive(ebps);

            hotro.GetComponent<hotdogrotata>().enabled = true;

            AudioListener.volume = 1;
        }
    }
}
