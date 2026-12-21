using JetBrains.Annotations;
using UnityEngine;

public class WallMoveDown : MonoBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = new Vector3(1, 1, Random.Range(20, 40));
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, -speed, 0);

        if (transform.position.y < -16) 
        {

            Destroy(this.gameObject);

        }
    }
}
