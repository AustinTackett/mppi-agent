using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class shrinkAndDelete : MonoBehaviour
{
    public float secondsPerPercent;
    private int percentage = 10000;
    public float startScale = 1.4f;
    private Vector3 percent;
    private placeObjects objectPlacer;
    private GameObject AI;
    // Start is called beforeS the first frame update
    void Start()
    {
        AI = GameObject.Find("AI");
        objectPlacer = AI.GetComponent<placeObjects>();
        percent = new Vector3(startScale / 10000.0f, startScale / 10000.0f, startScale / 10000.0f);
        InvokeRepeating("shrink", 1f, secondsPerPercent);  //1s delay, repeat every 1s
    }

    private void shrink()
    {
        if (!objectPlacer.blackHoleSpawned)
        {
            float percentSize = (float)percentage / (float)100;
            if (percentage > 0)
            {

                this.transform.localScale -= percent;
                percentage--;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
    }
}
