using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Microlight.MicroBar;

public class playerHealth : MonoBehaviour
{
    public int maxHealth = 500;
    public int currentHealth;
    public bool dead = false;
    public GameObject playerSound;
    [SerializeField] MicroBar hpbar;
    void Start()
    {
        currentHealth = maxHealth;
        hpbar.Initialize(maxHealth);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (currentHealth <= 0 && !dead)
        {
            int scene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(scene, LoadSceneMode.Single);
            dead = true;
        }
        hpbar.UpdateHealthBar(currentHealth);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "enemyFire")
        {
            currentHealth -= other.GetComponent<bullet>().damage; //implement enemy bullet script
            GameObject generatedTile = Instantiate(playerSound, this.transform.position, this.transform.rotation); //spawn the tile
            generatedTile.GetComponent<AudioSource>().Play();
            StartCoroutine(deleteSound(generatedTile));
            Destroy(other.gameObject);
        }
    }

    IEnumerator deleteSound(GameObject soundObject)
    {
        yield return new WaitForSeconds(2f);
        Destroy(soundObject);
    }
}
