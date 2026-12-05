using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
//using static Unity.VisualScripting.Round<TInput, TOutput>;
using static UnityEngine.LightAnchor;

public class UfoAttack : MonoBehaviour
{
    public GameObject main;
    public moveUFO moveUFO;
    public float distanceToAttack = 0.5f;
    public GameObject bullet;
    private bool running = false;
    public bool attacking = false;
    public bool chasing = false;
    public GameObject hum;
    public Transform mid;
    bool first = true;
    bool alreadyPlaying = false;

    // Start is called before the first frame update
    void Start()
    {
        moveUFO = main.GetComponent<moveUFO>();  
    }

    void startAudio()
    {
        if (!alreadyPlaying)
        {
            hum.GetComponent<AudioSource>().Play();
            alreadyPlaying = true;
        }
    }

    void stopAudio()
    {
        hum.GetComponent<AudioSource>().Stop();
        alreadyPlaying = false;
    }

    IEnumerator attack(Vector3 playerPos)
    {
        stopAudio();
        running = true;
        GameObject generatedTile = Instantiate(bullet, mid.position, this.transform.rotation); //spawn the tile
        generatedTile.GetComponent<bullet>().fireDirection = playerPos;
        this.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(2f);
        main.GetComponent<Rigidbody>().velocity = Vector3.zero;
        running = false;
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player" && !first)
        {
            float dist = (Vector3.Distance(other.transform.position, this.transform.position));
            dist = Math.Abs(dist);
            if (dist < distanceToAttack)
            {
                stopAudio();
                if (!running)
                {
                    StartCoroutine(attack(other.transform.position));
                    attacking = true;
                    chasing = false;
                }
            }
            else if (!moveUFO.flying)
            {
                startAudio();
                StartCoroutine(moveUFO.movement(other.transform.position, this.transform.position));
                attacking = false;
                chasing = true;
            }      
        }
        if (first)
        {
            first = false;
        }
    }
}
