using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Composites;

public class createSoundList : MonoBehaviour
{
    public int numOfSongs;
    public AudioClip[] songs;
    // Start is called before the first frame update

    public AudioClip[] getSongs()
    {
        return songs;
    }
}
