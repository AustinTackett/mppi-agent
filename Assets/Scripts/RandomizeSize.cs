using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using UnityEngine;

public class RandomizeSize : MonoBehaviour
{
    generateSpace spaceGenerator;
    public double minScale;
    public float scale;
    // Start is called before the first frame update
    void Start()
    {
        spaceGenerator = GameObject.Find("AI").GetComponent<generateSpace>();
        double scaleFactor = spaceGenerator.getRandDouble(minScale);
        scale = (float)scaleFactor;
        Vector3 scaler = new Vector3(gameObject.transform.localScale.x * (float)scaleFactor, gameObject.transform.localScale.y * (float)scaleFactor, gameObject.transform.localScale.z * (float)scaleFactor);
        this.transform.localScale = scaler;
    }

    public void forceSize(Vector3 size)
    {
        this.transform.localScale = size;
    }
}
