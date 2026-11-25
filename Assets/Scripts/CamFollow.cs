using UnityEngine;

public class CamFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Cube.transform.position;
    }
    //https://discussions.unity.com/t/how-do-i-move-an-object-to-the-position-of-another-object-when-a-key-is-pressed/232750
}
