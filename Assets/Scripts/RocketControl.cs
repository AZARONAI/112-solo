using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RocketControl : MonoBehaviour
{
    //create fields for exposed object references in inspector
    public Rigidbody rb;
    public ParticleSystem particles;
    public AudioSource thruster;

    //declare a publically exposed variable to hold the rockets thrust power
    public int Power;
    //create private varibales to store whether left and right are being pressed
    bool leftPressed = false;
    bool rightPressed = false;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

       

            //check if the right key is held down
            if (Input.GetKey(KeyCode.RightArrow))
            {
            //set rightpressed to true
                rightPressed = true;
            }
            //check if the right key isnt held down
            else
            {
            //set rightpressed to false
            rightPressed = false;
            }

            //check if the left key is held down
            if (Input.GetKey(KeyCode.LeftArrow))
            {

                //set leftpressed to true
                leftPressed = true;
            }
            //check if the left key isnt held down
            else
            {
                //set leftpressed to false
                leftPressed = false;
            }

            //if both left and right are pressed together
            if (leftPressed && rightPressed)
            {
                //set left and right pressed variables to false to stop rotations
                rightPressed = false;
                leftPressed = false;
            }

            //if only left is pressed
            if (leftPressed)
            {
                //spin the rocket to the left
                transform.Rotate(new Vector3(0, 200, 0) * Time.deltaTime);  //from roll a ball tutorial, creating collectables
            }

            //if only right is pressed
            if (rightPressed)
            {
                //spin the rocket to the right
                transform.Rotate(new Vector3(0, -200, 0) * Time.deltaTime);  //from roll a ball tutorial, creating collectables
            }


           
            //check if space is held down
            if (Input.GetKey(KeyCode.Space))
            {

                //add a forward force to the rocket object with a power of the value in the power variable
                rb.AddRelativeForce(Vector3.forward * Power);



                //checks if the particles are off (prevents unwanted behaviour of particles disappearing)
                if (!particles.isEmitting)
                {

                    //start the fire particles
                    particles.Play();

                     //play the thruster sound when space is pressed (in this if statement to prevent it trying to play the ausdio every frame)
                    thruster.Play();
                }
               
            } else
            {
                
                //end the thruster sound when space is released
                thruster.Stop();

               //checks if the particles are on (prevents unwanted behaviour of particles disappearing)
               if (particles.isEmitting)
               {

                    //start the fire particles
                    particles.Stop();

               }

            }

        }

    //if the rocket collides with something
    private void OnCollisionEnter(Collision collision)
    {

        //load the lose scene
        SceneManager.LoadScene("Lose");


    }
}



