using JetBrains.Annotations;
using UnityEngine;

public class WallMoveDown : MonoBehaviour
{
    //create a private variable to store the walls speed
    private float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //give the wall a random integer size between 20 and 39
        transform.localScale = new Vector3(1, 1, Random.Range(20, 40));

        //assign the speed variable to a random float number between 0.005 and 0.015
        speed = Random.Range(0.005f, 0.015f);
    }

    // Update is called once per frame
    void Update()
    {

        //moves the wall down by its speed once per frame
        transform.position += new Vector3(0, -speed, 0);

        //checks if the wall has moved off screen
        if (transform.position.y < -16) 
        {

            //destroy the wall once its no longer visible
            Destroy(this.gameObject);

        }
    }
}
