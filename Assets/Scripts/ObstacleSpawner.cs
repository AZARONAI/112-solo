using UnityEngine;
using System.Collections;
using TMPro;

public class ObstacleSpawner : MonoBehaviour
{

    public TextMeshProUGUI displayText;
    public GameObject RightWall;
    public GameObject LeftWall;
    public GameObject UpWall;
    public GameObject DownWall;

    private int WallType;
    private float delay = 2.5f;
    private int score = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        while (true)
        {
           // WallType = 
            WallType = Random.Range(1, 6);
            Debug.Log(WallType);

            switch (WallType)
            {
                case 1:


                    var pos = new Vector3(0, Random.Range(-14, 20), -40);
                    Instantiate(RightWall, pos, transform.rotation);
                    

                    break;

                case 2:

                    var pos2 = new Vector3(0, Random.Range(-14, 20), 32);
                    Instantiate(LeftWall, pos2, transform.rotation);
                  
                    break;

                case 3:

                    var pos3 = new Vector3(0, 26, Random.Range(-35, 28));
                    Instantiate(DownWall, pos3, transform.rotation);
               
                    break;

                case 4:

                    var pos4 = new Vector3(0, -16, Random.Range(-35, 28));
                    Instantiate(UpWall, pos4, transform.rotation);
                
                    break;

                case 5:

                    var pos5 = new Vector3(0, -16, Random.Range(-35, -23));
                    Instantiate(UpWall, pos5, transform.rotation);
                    pos5 = new Vector3(0, -16, Random.Range(26, 28));
                    Instantiate(UpWall, pos5, transform.rotation);
                    

                    break;

                case 6:
                    var pos6 = new Vector3(0, -16, Random.Range(-35, -23));
                    Instantiate(DownWall, pos6, transform.rotation);
                    pos6 = new Vector3(0, -16, Random.Range(26, 28));
                    Instantiate(DownWall, pos6, transform.rotation);
                   

                    break;

                case 7:


                    var pos7 = new Vector3(0, Random.Range(0, 20), -40);
                    Instantiate(RightWall, pos7, transform.rotation);
                    pos7 = new Vector3(0, Random.Range(-14, 6), -40);
                    Instantiate(RightWall, pos7, transform.rotation);

                    break;

                case 8:

                    var pos8 = new Vector3(0, Random.Range(0, 20), -40);
                    Instantiate(RightWall, pos8, transform.rotation);
                    pos8 = new Vector3(0, Random.Range(-14, 6), -40);
                    Instantiate(RightWall, pos8, transform.rotation);

                    break;

                default: break;
            }


            score += 1;

            if (score > 10)
            {

                delay = 2f;

            }
            else if (score > 20)
            {

                delay = 1.5f;

            }
            else if (score > 30)
            {

                delay = 0.5f;

            } else if (score > 45)
            {

                delay = 0.25f;

            } else if (score > 55)
            {

                 delay = 0.1f;

            }



        yield return new WaitForSeconds(delay);
        }







    }

    // Update is called once per frame
    void Update()
    {
       displayText.text = score.ToString();
    }
}
