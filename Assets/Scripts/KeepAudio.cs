using UnityEngine;
using UnityEngine.SceneManagement;

public class KeepAudio : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        DontDestroyOnLoad(this);
        SceneManager.LoadScene("Title");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
