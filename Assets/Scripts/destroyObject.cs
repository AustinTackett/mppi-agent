using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destroyObject : MonoBehaviour
{
    public GameObject AI;
    public placeObjects manager;

    public void Start()
    {
        manager = AI.GetComponent<placeObjects>();
    }

    public void OntriggerExit(Collider other)
    {
        if (other.tag == "spawnable")
        {
            string key = Convert.ToString((int)Math.Floor(gameObject.GetComponent<Transform>().localPosition.x)) + " " + Convert.ToString((int)Math.Floor(gameObject.GetComponent<Transform>().localPosition.y)) + " " + Convert.ToString((int)Math.Floor(gameObject.GetComponent<Transform>().localPosition.z));
            manager.currentSpawnedObjects.Remove(key);
            placeObjects.NotifyObjectRemoved(other.gameObject);
            Destroy(other.gameObject);
        }
    }
}