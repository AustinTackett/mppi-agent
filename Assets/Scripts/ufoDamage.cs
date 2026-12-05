using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;
using static UnityEngine.LightAnchor;

public class ufoDamage : MonoBehaviour
{
    public GameObject partOne;
    public GameObject partTwo;
    public int maxHealth;
    public int currentHealth;
    public int bulletDamage;
    [SerializeField] MicroBar hpbar;
    public GameObject AI;
    public placeObjects objectPlacer;
    public GameObject ufoMain; //set ourself
    public deleteSelf ufoKeyGetter;
    public GameObject emit;
    private bool first = true;
    private bool dead = false;
    public string key;
    public GameObject explodeSound;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        AI = GameObject.Find("AI");
        objectPlacer = AI.GetComponent<placeObjects>();
        hpbar.Initialize(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (first)
        {
            ufoKeyGetter = ufoMain.GetComponent<deleteSelf>();
            key = ufoKeyGetter.key;
            Vector3 newRotation = new Vector3(-170, 0, 0);
            ufoMain.transform.eulerAngles = newRotation;
            first = false;
        }
        hpbar.UpdateHealthBar(currentHealth);
        if (currentHealth <= 0 && !dead)
        {
            hpbar.FadeBar(false, 1f);
            objectPlacer.objectPool[key].type = "Empty";
            explodeSound.GetComponent<AudioSource>().Play();
            partOne.GetComponent<expel>().isExploded = true;
            partTwo.GetComponent<expel>().isExploded = true;
            dead = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "bullet")
        {
            currentHealth -= bulletDamage;
            if (!dead)
            {
                GameObject generatedTile = Instantiate(emit, this.transform.position, this.transform.rotation); //spawn the tile
                generatedTile.GetComponent<ParticleSystem>().Play();
                generatedTile.GetComponent<AudioSource>().Play();
            }
        }
    }
}
