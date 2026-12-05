using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotateObject : MonoBehaviour
{
    //Rotational Speed
    public float speed = 0f;

    //Forward Direction
    public bool ForwardX = false;
    public bool ForwardY = false;
    public bool ForwardZ = false;

    //Reverse Direction
    public bool ReverseX = false;
    public bool ReverseY = false;
    public bool ReverseZ = false;
    public bool random = true;

    private System.Random rand;

    private void Start()
    {
        if (random)
        {
            rand = new System.Random();
            if (rand.NextDouble() > 0.5)
            {
                ForwardX = true;
            }
            else
            {
                ReverseX = true;
            }
            if (rand.NextDouble() > 0.5)
            {
                ForwardY = true;
            }
            else
            {
                ReverseY = true;
            }
            if (rand.NextDouble() > 0.5)
            {
                ForwardZ = true;
            }
            else
            {
                ReverseZ = true;
            }
        }
    }
    void LateUpdate()
    {
        //Forward Direction
        if (ForwardX == true)
        {
            transform.Rotate(Time.deltaTime * speed, 0, 0, Space.Self);
        }
        if (ForwardY == true)
        {
            transform.Rotate(0, Time.deltaTime * speed, 0, Space.Self);
        }
        if (ForwardZ == true)
        {
            transform.Rotate(0, 0, Time.deltaTime * speed, Space.Self);
        }
        //Reverse Direction
        if (ReverseX == true)
        {
            transform.Rotate(-Time.deltaTime * speed, 0, 0, Space.Self);
        }
        if (ReverseY == true)
        {
            transform.Rotate(0, -Time.deltaTime * speed, 0, Space.Self);
        }
        if (ReverseZ == true)
        {
            transform.Rotate(0, 0, -Time.deltaTime * speed, Space.Self);
        }

    }

}
