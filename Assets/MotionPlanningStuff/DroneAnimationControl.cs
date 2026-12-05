using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneAnimationControl : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float VelocityThreshold = 0.01f;
    [SerializeField] private ParticleSystem particles;

    private bool isPlaying = false;

    // Update is called once per frame
    void Update()
    {
        Vector3 velocity = rb.velocity;
        if (velocity.magnitude > VelocityThreshold)
        {
            if (!isPlaying)
            {
                particles.Play();
                isPlaying = true;
            }
        }
        else
        {
            particles.Stop();
            isPlaying = false;
        }
    }
}
