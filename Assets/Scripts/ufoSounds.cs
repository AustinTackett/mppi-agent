using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ufoSounds : MonoBehaviour
{
    public AudioSource playerMusic;
    public bool first = true;
    void Start()
    {
        playerMusic = GameObject.Find("CurrentMusic").GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerMusic.Stop();
            this.GetComponent<AudioSource>().Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            this.GetComponent<AudioSource>().Stop();
            playerMusic.Play();
        }
    }
}
