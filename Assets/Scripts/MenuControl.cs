using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //checks if the space key is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //loads the game scene
            SceneManager.LoadScene("game");

        }

        //checks if the down arrow is being pressed
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {

            //loads the controls scene
            SceneManager.LoadScene("Controls");

        }
    }
}

