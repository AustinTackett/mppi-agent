using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.LegacyInputHelpers;

public class gunFire : MonoBehaviour
{
    bool leftPressed;
    bool rightPressed;
    public XRController left;
    public XRController right;
    Vector3 gunDirection;
    public GameObject player;
    private movement movement;
    public bool isLeft;
    private float elapsed = 0;
    private bool running = false;
    public GameObject bullet;
    public GameObject target;
    public bool isInAura = false;
    [SerializeField] bool testGunfire = false;

    // Start is called before the first frame update
    void Start()
    {
        movement = player.GetComponent<movement>();
    }

    IEnumerator fire()
    {
        running = true;
        GameObject generatedTile = Instantiate(bullet, this.transform.position, this.transform.rotation); //spawn the tile
        generatedTile.GetComponent<bullet>().fireDirection = gunDirection;
        generatedTile.GetComponent<bullet>().playerMultiplier = movement.force;
        this.GetComponent<AudioSource>().Play();
        if (isLeft)
        {
            left.SendHapticImpulse(0.5f, 0.2f);
        }
        else
        {
            right.SendHapticImpulse(0.5f, 0.2f);
        }
        yield return new WaitForSeconds(0.5f);
        running = false;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (isInAura)
        {
            if (isLeft)
            {
                gunDirection = target.transform.position;
                if (movement.leftPressed && !running)
                {
                    StartCoroutine(fire());
                }
            }
            else
            {
                gunDirection = target.transform.position;
                if (movement.rightPressed && !running)
                {
                    StartCoroutine(fire());
                }
            }
            if (testGunfire)
            {
                gunDirection = target.transform.position;
                if (!running)
                {
                    StartCoroutine(fire());
                    testGunfire = false;
                }
            }
        }
    }
}
