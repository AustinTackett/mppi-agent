using UnityEngine;
using System;

public class storeObject : MonoBehaviour
{
    public class CelestialObject
    {
        public Vector3 position;
        public Vector3 size;
        public Quaternion rotation;
        public Color[] listOfColors;
        public GameObject actualObject;
        public string type;
        public GameObject prefab; // should be a prefab from the list of placeObjects, not the prefac itself
        public bool ForwardX = false;
        public bool ForwardY = false;
        public bool ForwardZ = false;
        public bool ReverseX = false;
        public bool ReverseY = false;
        public bool ReverseZ = false;
        public placeObjects AI;
        private string key;
        public bool alreadyColored = false;


        public bool rotates = false;
        public bool scales = true;
        public bool colored = false;

        public CelestialObject(string objectType, Vector3 sizeOfObject, Quaternion rot, GameObject model, Vector3 pos, placeObjects aI, GameObject referenceObj)
        {
            this.type = objectType;
            this.size = sizeOfObject;
            this.rotation = rot;
            this.prefab = model;
            this.position = pos;
            this.AI = aI;
            this.actualObject = referenceObj;
            key = Convert.ToString(pos.x) + " " + Convert.ToString(pos.y) + " " + Convert.ToString(pos.z);
        }

        public Vector3 getPosition()
        {
            return this.position;
        }

        public Quaternion getRotation()
        {
            return this.rotation;
        }

        public Vector3 getSize()
        {
            return this.size;
        }

        public Color[] getColors()
        {
            return this.listOfColors;
        }

        public string getType()
        {
            return this.type;
        }

        public GameObject getPrefab()
        {
            return this.prefab;
        }

        public void setColorList(Color[] list)
        {
            if (list == null)
            {
                Debug.Log("warning: set empty color list!");
            }
            this.listOfColors = list;
        }

        public Color[] getColorList(bool print = false)
        {
            if (print)
            {
                foreach (Color color in this.listOfColors)
                {
                    Debug.Log(color.ToString());
                }
            }
            return listOfColors;
        }

        public void reSpawnObject()
        {
            if (type != "Emtpy")
            {
                GameObject tile = Instantiate(prefab, position, rotation);
                this.actualObject = tile;
                tile.GetComponent<deleteSelf>().key = key;
                foreach (Transform child in tile.GetComponent<Transform>())
                {
                    child.rotation = rotation;
                    if (rotates)
                    {
                        child.GetComponent<rotateObject>().ReverseX = this.ReverseX;
                        child.GetComponent<rotateObject>().ReverseY = this.ReverseY;
                        child.GetComponent<rotateObject>().ReverseZ = this.ReverseZ;
                        child.GetComponent<rotateObject>().ForwardX = this.ForwardX;
                        child.GetComponent<rotateObject>().ForwardY = this.ForwardY;
                        child.GetComponent<rotateObject>().ForwardZ = this.ForwardZ;
                    }
                    if (scales)
                    {
                        child.localScale = size;
                    }
                    if (colored)
                    {
                        child.GetComponent<RandomColoredMaterial>().setKey(key);
                        child.GetComponent<RandomColoredMaterial>().froceColors(listOfColors);
                    }
                }
                Debug.Log("respawned: " + this.type);
                AI.currentSpawnedObjects[key] = true;

            }           
        }

        public void printObject()
        {
            if (colored)
            {
                Debug.Log(listOfColors.ToString());
            }
            if (scales)
            {
                Debug.Log(size.ToString());
            }
            Debug.Log(rotation.ToString());
            Debug.Log(type);
            Debug.Log(prefab.name);
        }
    }
}
