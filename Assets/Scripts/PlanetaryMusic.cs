using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetaryMusic : MonoBehaviour
{
    System.Random rand = new System.Random();
    private AudioClip[] songs;
    public AudioClip songToPlay;
    public AudioSource playerMusic;
    private float scale;
    bool first = true;
    public RandomizeSize randomizeSize;
    // Start is called before the first frame update
    void Start()
    {
        songs = this.GetComponent<createSoundList>().getSongs();
        int pick = rand.Next(songs.Length);
        songToPlay = songs[pick];
        playerMusic = GameObject.Find("CurrentMusic").GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerMusic = GameObject.Find("CurrentMusic").GetComponent<AudioSource>();
            playerMusic.Stop();
            this.GetComponent<AudioSource>().PlayOneShot(songToPlay, 1f);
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

    private void Update()
    {
        if (first)
        {
            randomizeSize = this.gameObject.GetComponentInParent<RandomizeSize>();
            scale = randomizeSize.scale;
            this.transform.SetParent(this.gameObject.transform.parent.gameObject.transform.parent.gameObject.transform, false);
            this.GetComponent<Transform>().localScale = new Vector3(1, 1, 1);
            this.GetComponent<SphereCollider>().radius = 0.9f + (0.5f * scale);
            this.GetComponent<AudioSource>().maxDistance = 1.0f + (0.5f * scale);
            first = false;
        }
    }
}
