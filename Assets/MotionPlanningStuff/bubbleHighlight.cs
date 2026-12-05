using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bubbleHighlight : MonoBehaviour
{
    [SerializeField] float radius = 1.0f;
    [SerializeField] Color color = Color.white;
    [SerializeField] Vector3 spawnOne = Vector3.zero;
    [SerializeField] Vector3 spawnTwo = Vector3.zero;
    [SerializeField] Vector3 spawnThree = Vector3.zero;
    private void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawWireSphere(spawnOne, radius);
        Gizmos.DrawWireSphere(spawnTwo, radius);
        Gizmos.DrawWireSphere(spawnThree, radius);
    }
}
