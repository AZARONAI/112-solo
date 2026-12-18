using JetBrains.Annotations;
using UnityEngine;

public class WallMoveDown : MonoBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, -speed, 0);
    }
}
