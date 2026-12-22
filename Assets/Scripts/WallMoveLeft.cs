using JetBrains.Annotations;
using UnityEngine;

public class WallMoveLeft : MonoBehaviour
{
    //create a private variable to store the walls speed
    private float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //give the wall a random integer size between 7 and 13
        transform.localScale = new Vector3(1, Random.Range(7, 14), 1);

        //assign the speed variable to a random float number between 0.005 and 0.02
        speed = Random.Range(0.005f, 0.02f);
    }

    // Update is called once per frame
    void Update()
    {

        //moves the wall left by its speed once per frame
        transform.position += new Vector3(0, 0, -speed);

        //checks if the wall has moved off screen
        if (transform.position.z < -40)
        {

            //destroy the wall once its no longer visible
            Destroy(this.gameObject);

        }
    }
}