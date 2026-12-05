using UnityEngine;
[RequireComponent(typeof(SphereCollider))]
public class SingularityCore : MonoBehaviour
{
    //This script is responsible for what happens when the pullable objects reach the core
    //by default, the game objects are simply turned off
    //as this is much more performant than destroying the objects
    public GameObject blackHoleOut;
    public GameObject AI;
    public placeObjects objectPlacer;
    public generateSpace spaceGenerator;
    public movement playerMovement;
    public bool teleported = false;

    void OnTriggerStay (Collider other) {
        if (other.tag == "Player")
        {
            this.redo();
        }
        else if(other.GetComponent<SingularityPullable>()){
            Destroy(other.gameObject);  
        }
    }

    void Awake(){
        if(GetComponent<SphereCollider>()){
            GetComponent<SphereCollider>().isTrigger = true;
        }
    }
    private void redo()
    {
        this.spaceGenerator.redo();
        this.objectPlacer.redo();
        this.playerMovement.nextFrame = true;
        teleported = true;
        Destroy(transform.parent.gameObject);
    }

    private void Start()
    {
        Vector3 spawnPos = new Vector3(0, 0, 0);
        Instantiate(blackHoleOut, spawnPos, Quaternion.Euler(0, 0, 0));
        AI = GameObject.Find("AI");
        playerMovement = GameObject.Find("XR Origin").GetComponent<movement>();
        objectPlacer = AI.GetComponent<placeObjects>();
        spaceGenerator = AI.GetComponent<generateSpace>();
    }
}
