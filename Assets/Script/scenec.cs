using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class scenec : MonoBehaviour {


    public string myScene;

    void Start()
    {
        Cursor.visible = true;
    }

	// Use this for initialization
	public void ChangeScene() {
        SceneManager.LoadScene(myScene);
        Cursor.visible = true;
    }
	

}
