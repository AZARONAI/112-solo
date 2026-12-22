using UnityEngine;
using System.Collections;
using TMPro;

public class ObstacleSpawner : MonoBehaviour
{

    //create fields for exposed object references in inspector
    public TextMeshProUGUI displayText;
    public GameObject RightWall;
    public GameObject LeftWall;
    public GameObject UpWall;
    public GameObject DownWall;

    //declare variable to hold the chosen wall type
    private int WallType;
    //declare variable to hold the current delay between wall spawns
    private float delay = 2.5f;
    //declare variable to hold score
    private int score = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //start is called as an ienumerator so that yeild waitforsevonds can be used
    IEnumerator Start()
    {
        //creates an infinite loop, update function isnt used as theres no way to stop it being called every frame
        while (true)
        {

            //sets the Wall type variable to a random integer number between 1 and 8
            WallType = Random.Range(1, 9);

            //switch statement using the WallType variable
            switch (WallType)
            {
                //if the WallType vartiable is a 1
                case 1:

                    //create a vector3 called pos and assign the new walls random start position to it
                    var pos = new Vector3(0, Random.Range(-14, 20), -40);
                    //creates the wall at the posiiton stored in pos
                    Instantiate(RightWall, pos, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 2
                case 2:

                    //create a vector3 called pos2 and assign the new walls random start position to it
                    var pos2 = new Vector3(0, Random.Range(-14, 20), 32);
                    //creates the wall at the posiiton stored in pos2
                    Instantiate(LeftWall, pos2, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 3
                case 3:

                    //create a vector3 called pos3 and assign the new walls random start position to it
                    var pos3 = new Vector3(0, 26, Random.Range(-35, 28));
                    //creates the wall at the posiiton stored in pos3
                    Instantiate(DownWall, pos3, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 4
                case 4:

                    //create a vector3 called pos4 and assign the new walls random start position to it
                    var pos4 = new Vector3(0, -16, Random.Range(-35, 28));
                    //creates the wall at the posiiton stored in pos4
                    Instantiate(UpWall, pos4, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 5
                case 5:

                    //create a vector3 called pos5 and assign the new walls random start position to it
                    var pos5 = new Vector3(0, -16, Random.Range(-35, -23));
                    //creates the wall at the posiiton stored in pos5
                    Instantiate(UpWall, pos5, transform.rotation);

                    //assign a new random start position to the pos5 variable
                    pos5 = new Vector3(0, -16, Random.Range(26, 28));
                    //creates the wall at the posiiton stored in pos5
                    Instantiate(UpWall, pos5, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 6
                case 6:

                    //create a vector3 called pos6 and assign the new walls random start position to it
                    var pos6 = new Vector3(0, -26, Random.Range(-35, -23));
                    //creates the wall at the posiiton stored in pos6
                    Instantiate(DownWall, pos6, transform.rotation);

                    //assign a new random start position to the pos6 variable
                    pos6 = new Vector3(0, -26, Random.Range(26, 28));
                    //creates the wall at the posiiton stored in pos6
                    Instantiate(DownWall, pos6, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 7
                case 7:

                    //create a vector3 called pos7 and assign the new walls random start position to it
                    var pos7 = new Vector3(0, Random.Range(0, 20), -40);
                    //creates the wall at the posiiton stored in pos7
                    Instantiate(RightWall, pos7, transform.rotation);

                    //assign a new random start position to the pos7 variable
                    pos7 = new Vector3(0, Random.Range(-14, 6), -40);
                    //creates the wall at the posiiton stored in pos7
                    Instantiate(RightWall, pos7, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable is a 8
                case 8:

                    //create a vector3 called pos8 and assign the new walls random start position to it
                    var pos8 = new Vector3(0, Random.Range(0, 20), 32);
                    //creates the wall at the posiiton stored in pos8
                    Instantiate(LeftWall, pos8, transform.rotation);

                    //assign a new random start position to the pos8 variable
                    pos8 = new Vector3(0, Random.Range(-14, 6), 32);
                    //creates the wall at the posiiton stored in pos8
                    Instantiate(LeftWall, pos8, transform.rotation);

                    //break from the switch statement
                    break;

                //if the WallType vartiable isnt 1-8 then break from the statement
                default: break;
            }

            //add 1 to the score every time a wall has spawned
            score += 1;

            //checks if score is above 10
            if (score > 10)
            {

                //set the delay between wall spawns to 2
                delay = 2f;

                //checks if score is above 20
            }
            else if (score > 20)

            {

                //set the delay between wall spawns to 1.5
                delay = 1.5f;

                //checks if score is above 30
            }
            else if (score > 30)
            {

                //set the delay between wall spawns to 0.5
                delay = 0.5f;

                //checks if score is above 45
            }
            else if (score > 45)
            {

                //set the delay between wall spawns to 0.25
                delay = 0.25f;

                //checks if score is above 55
            }
            else if (score > 55)
            {

                //set the delay between wall spawns to 0.1
                delay = 0.1f;

            }

            //pauses the loop for the duration of the delay
            yield return new WaitForSeconds(delay);
        }

    }

    // Update is called once per frame
    void Update()
    {
       //display the score on the screen
       displayText.text = score.ToString();
    }
}
