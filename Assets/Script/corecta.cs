using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class corecta : MonoBehaviour {

    private int nop = 0;

    public Text myText;

    public Text yText;

    public string myScene;

    public Transform canvas;

    // Use this for initialization
    void Start ()
    {
        Debug.Log("Number of pickups: " + nop);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pick Up"))
        {
            //Destroy(gameObject);
            other.gameObject.SetActive(false);
            ++nop;
            Debug.Log("Number of pickups: " + nop + "/10");

            myText.text = nop + "/10".ToString();
        }
        if (nop == 10)
        {
            SceneManager.LoadScene(myScene);
        }
        if (other.gameObject.CompareTag("Pick Uph"))
        {
            //Destroy(gameObject);
            other.gameObject.SetActive(false);
            yText.text = ("Hotdog Bomb!!");
            canvas.gameObject.SetActive(true);
        }
            //if (other.gameObject.CompareTag("Pick Uph"))
            //{
            //    //Destroy(gameObject);
            //    other.gameObject.SetActive(false);
            //}
        }
    //public void ChangeScene()
    //{

    //    if (nop == 5)
    //    {
    //        SceneManager.LoadScene(myScene);
    //    }
    //}
}
