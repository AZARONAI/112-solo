using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RocketControl : MonoBehaviour
{
    bool leftPressed = false;
    bool rightPressed = false;
    public Rigidbody rb;
    public int Power = 1;
    public ParticleSystem particles;

    public AudioSource thruster;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

       

      
            if (Input.GetKey(KeyCode.RightArrow))
            {
                rightPressed = true;
            }
            else
            {
                rightPressed = false;
            }

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                leftPressed = true;
            }
            else
            {
                leftPressed = false;
            }

            if (leftPressed && rightPressed)
            {
                rightPressed = false;
                leftPressed = false;
            }

            if (leftPressed)
            {
                transform.Rotate(new Vector3(0, 200, 0) * Time.deltaTime);  //from roll a ball tutorial, creating collectables
                //rb.AddTorque(Vector3.forward * 50);
            }

            if (rightPressed)
            {
                transform.Rotate(new Vector3(0, -200, 0) * Time.deltaTime);  //from roll a ball tutorial, creating collectables
            }


           

            if (Input.GetKey(KeyCode.Space))
            {

                rb.AddRelativeForce(Vector3.forward * Power);

                if (!particles.isEmitting)
                {
                    particles.Play();
                    thruster.Play();
                }
               
            } else
            {
                thruster.Stop();
               if (particles.isEmitting)
               {
                    particles.Stop();
               }

        }

            

        }

    private void OnCollisionEnter(Collision collision)
    {

        SceneManager.LoadScene("Lose");


    }
}



