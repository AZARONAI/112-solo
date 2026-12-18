using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{

    public GameObject RightWall;
    public GameObject LeftWall;
    public GameObject UpWall;
    public GameObject DownWall;

    private int WallType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        while (true)
        {

            WallType = Random.Range(1, 5);

            switch (WallType)
            {
                case 1:
                    break;

                case 2:
                    break;

                case 3:
                    break;

                case 4:
                    break;

                    default: break;
            }



            yield return new WaitForSeconds(5);
        }







    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
