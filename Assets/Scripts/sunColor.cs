using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class sunColor : MonoBehaviour
{
    public float MinHue = 0f;
    public float MaxHue = 1f;
    public float MinSaturation = 0f;
    public float MaximumSaturation = 1f;
    void Start()
    {
        //Color newColor = Random.ColorHSV();
        //Color newColor = Random.ColorHSV(0f, .5f);
        //Color newColor = Random.ColorHSV(0f, .25f, 0.4f, 1f);
        ApplyMaterial();

    }

    void ApplyMaterial()
    {
        List<Material> myMaterials = GetComponent<Renderer>().materials.ToList();
        foreach (Material mat in myMaterials)
        {
            Color newColor = Random.ColorHSV(MinHue, MaxHue, MinSaturation, MaximumSaturation);
            //Material generatedMaterial = new Material(Shader.Find("Standard"));
            //generatedMaterial.SetColor("_Color", newColor);
            mat.color = newColor;
            mat.SetColor("_EmissionColor", newColor * 4);
        }
    }
}
