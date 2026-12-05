using System;
using System.Collections.Generic;
using MEC;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.HableCurve;

public class placeObjects : MonoBehaviour
{
    public Vector3 bhCoords;
    private bool nextFrame = false;
    public bool deleteAll = false;
    public bool blackHoleSpawned = false;
    private int interval = 180;
    public Transform player;
    public int scale = 1;
    public generateSpace spaceGenerator;
    public GameObject[] planets;
    public GameObject[] asteroids;
    public GameObject[] shuttles;
    public GameObject[] stars;
    public GameObject[] moons;
    public GameObject[] celestialClouds;
    public GameObject[] ufos;
    public GameObject[] blackHole;
    public GameObject[] empty;
    public storeObject createObject;
    public IDictionary<string, storeObject.CelestialObject> objectPool = new Dictionary<string, storeObject.CelestialObject>();
    public IDictionary<string, bool> currentSpawnedObjects = new Dictionary<string, bool>();
    public static event System.Action<GameObject> OnObjectRemoved;

    public static void NotifyObjectRemoved(GameObject obj)
    {
        OnObjectRemoved?.Invoke(obj);
    }

    //"planet", "asteroid", "shuttle", "star", "moon", "celestialCloud", "ufo", "blackHole"
    public GameObject[] getTileType(string tileName)
    {
        GameObject[] returnVal = empty;
        if (tileName == "planet")
        {
            returnVal = planets;
        }
        else if (tileName == "asteroid")
        {
            returnVal = asteroids;
        }
        else if (tileName == "shuttle")
        {
            returnVal = shuttles;
        }
        else if (tileName == "star")
        {
            returnVal = stars;
        }
        else if (tileName == "moon")
        {
            returnVal = moons;
        }
        else if (tileName == "celestialCloud")
        {
            returnVal = celestialClouds;
        }
        else if (tileName == "ufo")
        {
            returnVal = ufos;
        }
        else if (tileName == "blackHole" && !blackHoleSpawned)
        {
            returnVal = blackHole;
            blackHoleSpawned = true;
        }
        return returnVal;
    }

    public IEnumerator<float> spawnTiles()
    {
        if (spaceGenerator.head < spaceGenerator.tail)
        {
            while (spaceGenerator.head < spaceGenerator.tail)
            {
                string[] tuple = spaceGenerator.queue[spaceGenerator.head];
                GameObject[] tempArray = getTileType(tuple[1]);
                int[] coords = spaceGenerator.getCoords(tuple[0]);
                int rot1 = spaceGenerator.getRand(0, 360);
                int rot2 = spaceGenerator.getRand(0, 360);
                int rot3 = spaceGenerator.getRand(0, 360);
                Vector3 spawnPos = new Vector3(coords[0] * scale, coords[1] * scale, coords[2] * scale);
                int size = tempArray.Length;
                int pick = spaceGenerator.getRand(0, size);
                GameObject tile = tempArray[pick];
                if (tempArray[0].name != "Empty" && tempArray[0].name != "blackHole")
                {
                    GameObject generatedTile = Instantiate(tile, spawnPos, Quaternion.Euler(rot1, rot2, rot3)); //spawn the tile
                    generatedTile.GetComponent<deleteSelf>().key = tuple[0];
                    foreach (Transform child in generatedTile.GetComponent<Transform>())
                    {
                        if (!objectPool.ContainsKey(tuple[0]))
                        {
                            var tempScript = child.GetComponent<RandomColoredMaterial>();
                            Vector3 tempSize = child.localScale;
                            Quaternion rotation = generatedTile.GetComponent<Transform>().localRotation;
                            storeObject.CelestialObject newEntry = new storeObject.CelestialObject(tuple[1], tempSize, rotation, tempArray[pick], spawnPos, this, child.gameObject);
                            var tempScriptTwo = child.GetComponent<rotateObject>();
                            if (tuple[1] == "planet")
                            {
                                //do stuff with script
                                newEntry.ReverseX = child.GetComponent<rotateObject>().ReverseX;
                                newEntry.ReverseY = child.GetComponent<rotateObject>().ReverseY;
                                newEntry.ReverseZ = child.GetComponent<rotateObject>().ReverseZ;
                                newEntry.ForwardX = child.GetComponent<rotateObject>().ForwardX;
                                newEntry.ForwardY = child.GetComponent<rotateObject>().ForwardY;
                                newEntry.ForwardZ = child.GetComponent<rotateObject>().ForwardZ;
                                newEntry.rotates = true;
                            }
                            if (tuple[1] == "planet" || tuple[1] == "asteroid" || tuple[1] == "moon")
                            {
                                child.GetComponent<RandomColoredMaterial>().setKey(tuple[0]);
                                newEntry.colored = true;
                            }
                            objectPool.Add(tuple[0], newEntry);
                            //Debug.Log("Item added to object pool");
                            if (!currentSpawnedObjects.ContainsKey(tuple[0]))
                            {                              
                                currentSpawnedObjects.Add(tuple[0], true);
                            }
                        }                   
                    }
                }
                if (!objectPool.ContainsKey(tuple[0]) && tuple[1] == "Empty")
                {
                    Color newColor = new Color(0, 0, 0, 0);
                    Color[] tempList = { newColor };
                    Vector3 tempSize = new Vector3(1, 1, 1);
                    Quaternion tempRot = Quaternion.Euler(0, 0, 0);
                    storeObject.CelestialObject newEntry = new storeObject.CelestialObject("Empty", tempSize, tempRot, empty[0], spawnPos, this, null);
                    newEntry.setColorList(tempList);
                    objectPool.Add(tuple[0], newEntry);
                    if (!currentSpawnedObjects.ContainsKey(tuple[0]))
                    {
                        currentSpawnedObjects.Add(tuple[0], true);
                    }
                }
                if (tuple[1] == "blackHole")
                {
                    GameObject generatedTile = Instantiate(blackHole[0], spawnPos, Quaternion.Euler(0, 0, 0));
                    bhCoords = spawnPos;
                }
                    spaceGenerator.decrementQueue();
                // add object to object pool to respawn
            }
        }
        yield return Timing.WaitForOneFrame;
    }

    public IEnumerator<float> updateChunk()
    {
        int x = (int)Math.Floor(player.position.x);
        int y = (int)Math.Floor(player.position.y);
        int z = (int)Math.Floor(player.position.z);
        int[] coords = { x, y, z };
        spaceGenerator.populate(coords, spaceGenerator.density);
        yield return Timing.WaitForOneFrame;
    }

    public void spawnFirstTiles()
    {
        while (spaceGenerator.head < spaceGenerator.tail)
        {
            string[] tuple = spaceGenerator.queue[spaceGenerator.head];
            GameObject[] tempArray = getTileType(tuple[1]);
            int[] coords = spaceGenerator.getCoords(tuple[0]);
            int rot1 = spaceGenerator.getRand(0, 361);
            int rot2 = spaceGenerator.getRand(0, 361);
            int rot3 = spaceGenerator.getRand(0, 361);
            Vector3 spawnPos = new Vector3(coords[0] * scale, coords[1] * scale, coords[2] * scale);
            int size = tempArray.Length;
            int pick = spaceGenerator.getRand(0, size);
            GameObject tile = tempArray[pick];
            //Debug.Log(tempArray[0].name);
            if (tempArray[0].name != "Empty" && tempArray[0].name != "blackHole")
            {
                GameObject generatedTile = Instantiate(tile, spawnPos, Quaternion.Euler(rot1, rot2, rot3)); //spawn the tile
                generatedTile.GetComponent<deleteSelf>().key = tuple[0];
                foreach (Transform child in generatedTile.GetComponent<Transform>())
                {
                    if (!objectPool.ContainsKey(tuple[0]))
                    {
                        var tempScript = child.GetComponent<RandomColoredMaterial>();
                        Vector3 tempSize = child.localScale;
                        Quaternion rotation = generatedTile.GetComponent<Transform>().localRotation;
                        storeObject.CelestialObject newEntry = new storeObject.CelestialObject(tuple[1], tempSize, rotation, tempArray[pick], spawnPos, this, child.gameObject);
                        var tempScriptTwo = child.GetComponent<rotateObject>();
                        if (tuple[1] == "planet")
                        {
                            //do stuff with script
                            newEntry.ReverseX = child.GetComponent<rotateObject>().ReverseX;
                            newEntry.ReverseY = child.GetComponent<rotateObject>().ReverseY;
                            newEntry.ReverseZ = child.GetComponent<rotateObject>().ReverseZ;
                            newEntry.ForwardX = child.GetComponent<rotateObject>().ForwardX;
                            newEntry.ForwardY = child.GetComponent<rotateObject>().ForwardY;
                            newEntry.ForwardZ = child.GetComponent<rotateObject>().ForwardZ;
                            newEntry.rotates = true;
                        }
                        if (tuple[1] == "planet" || tuple[1] == "asteroid" || tuple[1] == "moon")
                        {
                            child.GetComponent<RandomColoredMaterial>().setKey(tuple[0]);
                            newEntry.colored = true;
                        }
                        objectPool.Add(tuple[0], newEntry);
                        //Debug.Log("Item added to object pool");
                        if (!currentSpawnedObjects.ContainsKey(tuple[0]))
                        {
                            currentSpawnedObjects.Add(tuple[0], true);
                        }
                    }
                }
            }
            if (!objectPool.ContainsKey(tuple[0]) && tuple[1] == "Empty")
            {
                Color newColor = new Color(0, 0, 0, 0);
                Color[] tempList = { newColor };
                Vector3 tempSize = new Vector3(1, 1, 1);
                Quaternion tempRot = Quaternion.Euler(0, 0, 0);
                storeObject.CelestialObject newEntry = new storeObject.CelestialObject("Empty", tempSize, tempRot, empty[0], spawnPos, this, null);
                newEntry.setColorList(tempList);
                objectPool.Add(tuple[0], newEntry);
                if (!currentSpawnedObjects.ContainsKey(tuple[0]))
                {
                    currentSpawnedObjects.Add(tuple[0], true);
                }
            }
            if (tuple[1] == "blackHole")
            {
                GameObject generatedTile = Instantiate(blackHole[0], spawnPos, Quaternion.Euler(0, 0, 0)); //spawn the tile
                bhCoords = spawnPos;                                                                                          
            }
            spaceGenerator.decrementQueue();
        }

        //foreach (KeyValuePair<string, storeObject.CelestialObject> kvp in objectPool)
        //{
        //    Console.WriteLine("Key: {0}", kvp.Key);
        //}
    }

    public void setKeyFalse(string key)
    {
        //Debug.Log("key set as false");
        currentSpawnedObjects[key] = false;
    }

    public void redo()
    {
        this.deleteAll = true;
        this.currentSpawnedObjects.Clear();
        this.objectPool.Clear();
        this.blackHoleSpawned = false;
        this.nextFrame = true;
    }


    void Start()
    {
        spaceGenerator = this.GetComponent<generateSpace>();
        spaceGenerator.initiate();
        spawnFirstTiles();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (nextFrame)
        {
            this.deleteAll = false;
            this.nextFrame = false;
        }
        if (Time.frameCount % interval == 0)
        {
            Timing.RunCoroutine(updateChunk());
            Timing.RunCoroutine(spawnTiles());
        }
    }
}
