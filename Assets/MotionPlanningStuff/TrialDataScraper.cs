using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public enum Distance
{
    dSmall = 5,
    dMedium = 10,
    dLarge = 20
}

public class TrialDataScraper : MonoBehaviour
{

    //Output values
    [Header("ReadOnly")]
    [SerializeField] float distance;
    [SerializeField] int sampleCount;
    [SerializeField] int numCollisions;
    [SerializeField] float time; //In hundreths


    //Inputs
    [Header("Inputs")]
    [SerializeField] Distance dist = (Distance)5;
    [SerializeField] MPPIController mppi;
    [SerializeField] Transform MPPiAgent;
    [SerializeField] Transform XROrigin;
    [SerializeField] Vector3 spawnOne = Vector3.zero;
    [SerializeField] Vector3 spawnTwo = Vector3.zero;
    [SerializeField] Vector3 spawnThree = Vector3.zero;
    [SerializeField] float distToStop = 0.1f;
    [SerializeField] bool autoStop = true;


    //privates
    private float elapsedTime = 0;
    private int collisions = 0;
    private bool reachedPlayer = false;
    private Vector3 prevLocation;
    
    
    void Start()
    {
        sampleCount = mppi.numTrajectories;
        elapsedTime = 0;
        if (dist == Distance.dSmall)
        {
            XROrigin.position = spawnOne;
        }
        else if (dist == Distance.dMedium)
        {
            XROrigin.position = spawnTwo;
        }
        else
        {
            XROrigin.position = spawnThree;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!reachedPlayer)
        {
            elapsedTime += Time.deltaTime;
            Vector3 currentLocation = MPPiAgent.GetComponent<Rigidbody>().position;
            Vector3 velocityDir = prevLocation - currentLocation;
            distance += velocityDir.magnitude;
            prevLocation = currentLocation;
            if ((Vector3.Distance(currentLocation, XROrigin.position) < distToStop) && autoStop)
            {
                reachedPlayer = true;
            }
            numCollisions = collisions;
            time = elapsedTime;
        }
        if (dist == Distance.dSmall)
        {
            XROrigin.position = spawnOne;
        }
        else if (dist == Distance.dMedium)
        {
            XROrigin.position = spawnTwo;
        }
        else
        {
            XROrigin.position = spawnThree;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Player")
        {
            collisions++;
        }
    }
}
