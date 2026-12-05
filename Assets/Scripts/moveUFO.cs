using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
//using static Unity.VisualScripting.Round<TInput, TOutput>;

public class moveUFO : MonoBehaviour
{
    public float velocity = 5000f;
    public bool flying = false;

    public IEnumerator movement(Vector3 playerPos, Vector3 ufoPos)
    {
        flying = true;
        Vector3 direction = playerPos - ufoPos;
        Vector3.Normalize(direction);
        this.GetComponent<Rigidbody>().AddForce(velocity * direction * 1f * Time.deltaTime);
        yield return new WaitForSeconds(1f);
        this.GetComponent<Rigidbody>().velocity = Vector3.zero;
        flying = false;
    }
}
