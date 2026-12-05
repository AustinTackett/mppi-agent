using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class expel : MonoBehaviour
{
    public System.Random rand;
    public bool isExploded = false;
    public int velocity = 1000;
    public float rotScale = 10;

    // Update is called once per frame
    void Update()
    {
        if (isExploded)
        {
            this.GetComponent<Rigidbody>().isKinematic = false;
            rand = new System.Random();
            Transform childToRemove = this.transform;
            childToRemove.parent = null;
            Vector3 rot = new Vector3(rand.Next(0, 360), rand.Next(0, 360), rand.Next(0, 360));
            Vector3 direction = new Vector3(rand.Next(0, 360), rand.Next(0, 360), rand.Next(0, 360));
            direction.Normalize();
            rot.Normalize();
            this.GetComponent<Rigidbody>().AddForce(velocity * direction * 0.1f * Time.deltaTime);
            this.GetComponent<Rigidbody>().AddTorque(rot * rotScale);
            StartCoroutine(deleteSelf(2.5f));
        }
    }
    IEnumerator deleteSelf(float secs)
    {
        yield return new WaitForSeconds(secs);
        Destroy(this.gameObject);
    }
}
