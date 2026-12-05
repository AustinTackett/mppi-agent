using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Android;

public class RandomColoredMaterial : MonoBehaviour
{
    private bool first = true;
    public placeObjects AI;
    public string key;
    public float MinHue = 0f;
    public float MaxHue = 1f;
    public float MinSaturation = 0f;
    public float MaximumSaturation = 1f;
    public Color[] colorList;
    void Start()
    {
        //Color newColor = Random.ColorHSV();
        //Color newColor = Random.ColorHSV(0f, .5f);
        //Color newColor = Random.ColorHSV(0f, .25f, 0.4f, 1f);
        AI = GameObject.Find("AI").GetComponent<placeObjects>();
        int temp = GetComponent<Renderer>().materials.ToList().Count();
        colorList = new Color[temp];
        ApplyMaterial();
    }

    void ApplyMaterial()
    {
        List<Material> myMaterials = GetComponent<Renderer>().materials.ToList();
        int count = 0;
        foreach (Material mat in myMaterials)
        {
            if (mat.GetFloat("_EMISSION") == 1)
            {
                Color newColor = Random.ColorHSV(MinHue, MaxHue, MinSaturation, MaximumSaturation);
                mat.SetVector("_EmissionColor", newColor * 5);
                mat.SetVector("_BaseColor", newColor);
                colorList[count] = newColor;
                count++;
            }
            else if (mat.GetFloat("_keepColor") == 0)
            {
                Color newColor = Random.ColorHSV(MinHue, MaxHue, MinSaturation, MaximumSaturation);
                //Material generatedMaterial = new Material(Shader.Find("Standard"));
                //generatedMaterial.SetColor("_Color", newColor);
                mat.SetVector("_BaseColor", newColor);
                colorList[count] = newColor;
                count++;
            }
        }
    }

    public void froceColors(Color[] listOfColors)
    {
        List<Material> myMaterials = GetComponent<Renderer>().materials.ToList();
        int count = 0;
        foreach (Material mat in myMaterials)
        {
            if (mat.GetFloat("_EMISSION") == 1)
            {
                Color newColor = listOfColors[count];
                mat.SetVector("_EmissionColor", newColor * 5);
                mat.SetVector("_BaseColor", newColor);
                count++;
            }
            else if (mat.GetFloat("_keepColor") == 0)
            {
                Color newColor = listOfColors[count];
                //Material generatedMaterial = new Material(Shader.Find("Standard"));
                //generatedMaterial.SetColor("_Color", newColor);
                mat.SetVector("_BaseColor", newColor);
                count++;
            }
        }
    }

    public void setKey(string k)
    {
        this.key = k;
    }

    public void Update()
    {
        if (AI.objectPool.ContainsKey(key))
        {
            if (!AI.objectPool[key].alreadyColored)
            {
                //Debug.Log("here");
                AI.objectPool[key].setColorList(colorList);
                AI.objectPool[key].alreadyColored = true;           
            }
            if(first)
            {
                this.froceColors(AI.objectPool[key].getColorList());
                first = false;
            }
        }
    }
}