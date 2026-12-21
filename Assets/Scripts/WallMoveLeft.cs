using JetBrains.Annotations;
using UnityEngine;

public class WallMoveLeft : MonoBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = new Vector3(1, Random.Range(7, 14), 1);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, 0, -speed);

        if (transform.position.z < -40)
        {

            Destroy(this.gameObject);

        }
    }
}