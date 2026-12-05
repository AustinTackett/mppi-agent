using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class deleteSelf: MonoBehaviour
{
    public bool bhSpawned = false;
    public GameObject AI;
    public placeObjects manager;
    public int interval;
    private System.Random rand = new System.Random();
    public GameObject player;
    public float dist;
    public string key;

    public void Start()
    {
        AI = GameObject.Find("AI");
        manager = AI.GetComponent<placeObjects>();
        interval = rand.Next(30, 100);
        player = GameObject.Find("XR Origin");
    }

    public void FixedUpdate()
    {
        if (manager.deleteAll == true)
        {
            Destroy(this.gameObject);
        }
        if (manager.blackHoleSpawned)
        {
            bhSpawned = true;
        }
        if (bhSpawned)
        {
            if (!manager.blackHoleSpawned)
            {
                Destroy(this.gameObject);
            }
        }
        interval--;
        if (interval == 0)
        {
            AI = GameObject.Find("AI");
            manager = AI.GetComponent<placeObjects>();
            dist = Math.Abs(Vector3.Distance(this.gameObject.GetComponent<Transform>().localPosition, player.GetComponent<Transform>().localPosition));
            if (dist > (AI.GetComponent<generateSpace>().viewDistance * 2))
            {
                manager.setKeyFalse(key);
                Destroy(this.gameObject);
            }
            else
            {
                interval = rand.Next(30, 100);
            }           
        }
    }
}