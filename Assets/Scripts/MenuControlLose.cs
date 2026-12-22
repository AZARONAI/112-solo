using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControlLose : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //check if space is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {

            //load the title scene
            SceneManager.LoadScene("Title");

        }
    }
}
