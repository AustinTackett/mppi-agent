using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dismember : MonoBehaviour
{
    public bool hit = false;
    public int forceScale = 500;
    public int rotScale = 25;
    public ParticleSystem bloodCloud; // particle systems should be attatched to parent game object
    public ParticleSystem bloodStream;
    GameObject player;
    
    //function that dismembers the body part, and sets a coroutine to destroy it
    //applies a motion vector to the body part in the direction opposite the player
    //randomly applies a rotation vector
    private void dismemberPart()
    {
        System.Random rand = new System.Random();
        Transform childToRemove = this.transform;
        childToRemove.parent = null;
        Vector3 directionVector = this.transform.position - player.transform.position;
        directionVector.Normalize();
        this.GetComponent<Rigidbody>().AddForce(forceScale * directionVector * 0.1f * Time.deltaTime);
        Vector3 rot = new Vector3(rand.Next(0,360), rand.Next(0, 360), rand.Next(0, 360));
        this.GetComponent<Rigidbody>().AddTorque(rot * rotScale);
        this.bloodCloud.Play();
        this.bloodStream.Play();
        StartCoroutine(deleteBodyPart(3.5f));
    }

    // deletes detatched body part after 3.5 seconds
    IEnumerator deleteBodyPart(float secs)
    {
        yield return new WaitForSeconds(secs);
        Destroy(this.gameObject);
    }


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("XR Origin");
    }

    // Update is called once per frame
    void Update()
    {
        if (hit)
        {
            this.dismemberPart();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "bullet")
        {
            this.hit = true;
        }
    }
}
