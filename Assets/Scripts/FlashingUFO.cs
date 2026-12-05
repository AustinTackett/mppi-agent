using MEC;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FlashingUFO : MonoBehaviour
{
    float elapsed = 0f;
    bool first = true;
    List<Material> myMaterials;
    Color colorOne;
    Color colorTwo;
    // Start is called before the first frame update
    void Start()
    {
        myMaterials = GetComponent<Renderer>().materials.ToList();
    }

    void Update()
    {
        if (first)
        {
            //grab randomized colors
            colorOne = myMaterials[0].GetVector("_BaseColor");
            colorOne = myMaterials[1].GetVector("_BaseColor");
            first = false;
        }
        elapsed += Time.deltaTime;
        if (elapsed >= 0.7f)
        {
            elapsed = elapsed % 0.7f;
            myMaterials[0].SetVector("_BaseColor", colorOne);
            myMaterials[1].SetVector("_BaseColor", colorTwo);
            Color temp = colorOne;
            colorOne = colorTwo;
            colorTwo = temp;
        }
    }
}
