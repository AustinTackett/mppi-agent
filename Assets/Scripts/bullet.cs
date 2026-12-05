using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public Vector3 fireDirection;
    public int velocity = 900;
    public float playerMultiplier;
    bool first = true;
    public Material bulletMat;
    private int count = 0;
    public int frameWait = 0;
    public int damage = 10;

    // Update is called once per frame
    void Update()
    {
       if (first) //first update
        {
            Vector3 directionVector = fireDirection - this.transform.position;
            directionVector.Normalize();
            this.GetComponent<Rigidbody>().AddForce(((playerMultiplier + 1)*4) * velocity * directionVector * 0.1f * Time.deltaTime);
            first = false;
            StartCoroutine(deleteBullet(4f));
        }
        if (count == frameWait)
        {
            this.GetComponent<MeshRenderer>().material = bulletMat;
        }
        count++;
    }

    IEnumerator deleteBullet(float secs)
    {
        yield return new WaitForSeconds(secs);
        Destroy(this.gameObject);
    }
}
