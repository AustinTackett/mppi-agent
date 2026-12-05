using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.LegacyInputHelpers;
using UnityEngine;
//using static UnityEngine.InputManagerEntry;

public class movement : MonoBehaviour
{
    [SerializeField] bool debugMode = false;
    public Vector3 leftDirection;
    public Vector3 rightDirection;
    public bool nextFrame = false;
    public GameObject AI;
    public generateSpace detectBlackHole;
    public placeObjects objectPlacer;
    public GameObject moveableBody;
    public XRController left;
    public XRController right;
    public Transform rightControllerT;
    public InputHelpers.Button leftTrigger;
    public InputHelpers.Button rightTrigger;
    public InputHelpers.Button leftGrip;
    public InputHelpers.Button rightGrip;
    public bool leftPressed;
    public bool rightPressed;
    bool leftGripPressed;
    bool rightGripPressed;
    public float force = 0f;
    public Vector3 direction;
    public Vector3 directionL;
    public float forceScale;
    public ParticleSystem extL;
    public ParticleSystem extR;
    bool firstL = true;
    bool firstR = true;
    public Camera playerCamera;
    public Camera listenCamera;
    public float clipPlane;
    public AudioSource soundEffectR;
    public AudioSource soundEffectL;
    // Start is called before the first frame update
    public void applyMotionVector(Vector3 d, float forceMult)
    {
        moveableBody.GetComponent<Rigidbody>().AddRelativeForce(forceScale * d * forceMult * Time.deltaTime);
    }

    IEnumerator Start()
    {
        if (!debugMode)
        {
            detectBlackHole = AI.GetComponent<generateSpace>();
            objectPlacer = AI.GetComponent<placeObjects>();
            playerCamera.nearClipPlane = clipPlane;
            while (true)
            {
                yield return new WaitForSeconds(0.3f);
                CalcSpeed();
            }
        }
    }


    void CalcSpeed()
    {
        if (detectBlackHole.blackHoleSpawned)
        {
            listenCamera.GetComponent<AudioListener>().enabled = false;
            soundEffectR.Stop();
            extR.Stop();
            soundEffectL.Stop();
            extL.Stop();
            Vector3 direction = objectPlacer.bhCoords - moveableBody.GetComponent<Transform>().position;
            direction.Normalize();
            applyMotionVector(direction, 0.1f);
        }
        if ((!rightGripPressed) && (!leftGripPressed))
        {
            if (force > 0f)
            {
                force -= 0.25f;
            }
        }
        if (!rightGripPressed)
        {
            firstR = true;
            soundEffectR.Stop();
            extR.Stop();
        }
        if (!leftGripPressed)
        {
            firstL = true;
            soundEffectL.Stop();
            extL.Stop();
        }
        if (rightGripPressed && !detectBlackHole.blackHoleSpawned)
        {
            if (firstR)
            {
                soundEffectR.Play();
                extR.Play();
                firstR = false;
            }
            if (force <= 3.5f)
            {
                force += 0.1f;
            }
            applyMotionVector(direction, force);
        }
        if (leftGripPressed && !detectBlackHole.blackHoleSpawned)
        {
            if (firstL)
            {
                soundEffectL.Play();
                extL.Play();
                firstL = false;
            }
            if (force <= 3.5f)
            {
                force += 0.1f;
            }
            applyMotionVector(directionL, force);
        }
    }

    public void expell()
    {
        nextFrame = false;
        this.transform.position = new Vector3(0, 0, 0);
        Vector3 temp = UnityEngine.Random.insideUnitCircle.normalized;
        applyMotionVector(temp, 4f);
        detectBlackHole.blackHoleSpawned = false;
        objectPlacer.deleteAll = false;
        listenCamera.GetComponent<AudioListener>().enabled = true;
    }

    private void Update()
    {
        if (nextFrame)
        {
            expell();
        }
        playerCamera.nearClipPlane = clipPlane;
        Vector3 temp;
        Vector3 temp2;
        right.GetComponent<XRRayInteractor>().TryGetHitInfo(out temp, out _, out _, out _);
        left.GetComponent<XRRayInteractor>().TryGetHitInfo(out temp2, out _, out _, out _);
        direction = moveableBody.GetComponent<Transform>().position - temp;
        direction.Normalize();
        rightDirection = direction;
        directionL = moveableBody.GetComponent<Transform>().position - temp2;
        directionL.Normalize();
        leftDirection = directionL;
        right.inputDevice.IsPressed(rightTrigger, out rightPressed);
        left.inputDevice.IsPressed(leftTrigger, out leftPressed);
        right.inputDevice.IsPressed(rightGrip, out rightGripPressed);
        left.inputDevice.IsPressed(leftGrip, out leftGripPressed);
    }
}
