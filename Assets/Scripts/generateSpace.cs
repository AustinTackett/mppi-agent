using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class generateSpace : MonoBehaviour
{
    public bool blackHoleSpawned = false;
    public int normalBlackHoleLimit; // only edit me!!!
    public int blackHoleLimit;
    public placeObjects manager;
    public int seed = 0;
    public int viewDistance = 3;
    public int density = 1;
    public int head = 0;
    public int tail = 0;
    public string[][] queue = new string[100000][];
    int drawDistance = 5;
    IDictionary<string, string> sparseMatrix = new Dictionary<string, string>();
    IDictionary<string, string> sparseMatrixEdited = new Dictionary<string, string>();
    System.Random rand;
    int numOfItems = 8;
    string[] objects = { "planet", "asteroid", "shuttle", "star", "moon", "celestialCloud", "ufo", "blackHole" }; //objects that could appear
    int[] probs = { 400, 10, 800, 8000, 3000, 30, 7000, 2000}; //probability of object appearing given obect selection
    public IDictionary<string, string> relationships = new Dictionary<string, string>();

    /*
    instantiate_3D_grid takes a draw distance and initializes the starting 3D area.
    the draw distance represents how far the map generates from the player's position.
    default seed is zero, which randomizes the map, anything else will build the world
    based off of the seed.
    */
    private void instantiate_startingGrid(int draw = 3, int seed = 0, int density = 1)
    {
        if (seed == 0)
        {
            System.Random tempRand = new System.Random();
            seed = tempRand.Next(1, 100000000);
        }
        this.rand = new System.Random(seed);
        this.drawDistance = draw;
        for (int x = draw * (-1); x <= draw; x++)
        {
            for (int y = draw * (-1); y <= draw; y++)
            {
                for (int z = draw * (-1); z <= draw; z++)
                {
                    string coords = Convert.ToString(x) + " " + Convert.ToString(y) + " " + Convert.ToString(z);
                    sparseMatrix.Add(coords, pickObject(density));                 
                }
            }
        }
        int[] c = { 0, 0, 0 };
        regenChunk(c, density);
        return;
    }
    /* 
    Picks an item to populate a grid value with
    */
    public string pickObject(int density = 1)
    {
        bool chosen = false;
        string returnVal = "";
        int iter = 0;
        while (iter < density)
        {
            int item = rand.Next(0, numOfItems);
            int choose = rand.Next(0, probs[item] + 1);
            if (choose == probs[item])
            {
                returnVal = objects[item];
                chosen = true;
            }
            iter++;
        }
        if (!chosen || (returnVal == "blackHole"))
        {
            returnVal = "Empty";
        }
        return returnVal;
    }

    /*
    Checks if given coord is populated
    */
    public bool isPopulated(int[] coords)
    {
        string key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            return true;
        }
        return false;    
    }

    /*
    Checks if given coord is populated in the second matrix
    */
    public bool isPopulatedEdited(int[] coords)
    {
        string key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
        if (sparseMatrixEdited.ContainsKey(key))
        {
            return true;
        }
        return false;
    }

    /*
    Given a coordinate, populates unpopulated chunks in an area around the player, equal to the draw distance
    It should also add each dictionary entry to a queue of chunks that need to be spawned by the spawn script
    */
    public void populate(int[] coords, int density = 1)
    {
        for (int x = coords[0] - this.drawDistance; x <= this.drawDistance + coords[0]; x++)
        {
            for (int y = coords[1] - this.drawDistance; y <= this.drawDistance + coords[1]; y++)
            {
                for (int z = coords[2] - this.drawDistance; z <= this.drawDistance + coords[2]; z++)
                {
                    string temp = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
                    int[] c = { x, y, z };
                    if (!isPopulated(c))
                    {
                        string key = Convert.ToString(x) + " " + Convert.ToString(y) + " " + Convert.ToString(z);
                        sparseMatrix.Add(key, pickObject(density));
                    }                  
                }
            }
        }
        regenChunk(coords, density);
    }

    /*
    returns a random int in the range of start through stop
    */
    public int getRand(int start, int stop)
    {
        return this.rand.Next(start, stop);
    }

    /*
    returns a random double in the range of start through stop
    */
    public double getRandDouble(double min)
    {
        double returnVal = 0;
        while (returnVal < min)
        {
            returnVal = this.rand.NextDouble();
        }
        return returnVal;
    }

    public void decrementQueue()
    {
        this.head++;
        if (this.head >= this.tail)
        {
            this.head = 0;
            this.tail = 0;
        }
        return;
    }

    //Converts the string cords format into an array of ints
    public int[] getCoords(string coord)
    {
        int count = 0;
        string tempString = "";
        int[] nums = new int[3];
        foreach (char c in coord)
        {
            if (c == (char)32)
            {
                nums[count] = Int32.Parse(tempString);
                tempString = "";
                count++;
            }
            else
            {
                tempString += c;
            }
        }
        nums[count] = Int32.Parse(tempString);
        return nums;
    }

    /* 
    Picks an item to populate a grid value with after calculating new spawn rates
    */
    public string clump(string[] neighbors, string start, int density)
    {
        bool keep = false;
        string brother = "Empty";
        if (relationships.ContainsKey(start))
        {
            brother = relationships[start];
        }
        int brotherNumber = numOfItems + 1;
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] == brother)
            {
                brotherNumber = i;
            }
        }

        int[] newProbs = new int[numOfItems];
        probs.CopyTo(newProbs, 0);

        if (brotherNumber != numOfItems + 1)
        {
            newProbs[brotherNumber] = newProbs[brotherNumber] / newProbs[brotherNumber];
        }

        foreach (string neighbor in neighbors)
        {
            if (relationships.ContainsKey(start))
            {
                if (relationships[start] == neighbor)
                {
                    keep = true;
                }
            }
        }

        bool chosen = false;
        string returnVal = "";
        int iter = 0;
        while (iter < density & !keep)
        {
            int item = rand.Next(0, numOfItems);
            int choose = rand.Next(0, newProbs[item] + 1);
            if (choose == newProbs[item])
            {
                returnVal = objects[item];
                chosen = true;
            }
            iter++;
        }
        if (!chosen & !keep)
        {
            returnVal = "Empty";
        }
        if (returnVal == "blackHole")
        {
            if (blackHoleSpawned || blackHoleLimit > 0)
            {
                returnVal = "Empty";
            }
            if (!blackHoleSpawned && blackHoleLimit <= 0)
            {
                blackHoleSpawned = true;
            }
        }
        if (returnVal != "Empty")
        {
            blackHoleLimit--;
        }
        return returnVal;
    }

    //Takes a coordinate and resets its value after figuring out its neighbors values and recalculating the odds
    public string setChunkFromNeighbors(int[] coords, int density)
    {
        string newVal = "NULL";
        string[] neighbors = { "NULL", "NULL", "NULL", "NULL", "NULL", "NULL", };
        string key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2] + 1);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[0] = sparseMatrix[key];
        }
        key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1] - 1) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[1] = sparseMatrix[key];
        }
        key = Convert.ToString(coords[0] - 1) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[2] = sparseMatrix[key];
        }
        key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2] - 1);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[3] = sparseMatrix[key];
        }
        key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1] + 1) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[4] = sparseMatrix[key];
        }
        key = Convert.ToString(coords[0] + 1) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            neighbors[5] = sparseMatrix[key];
        }

        key = Convert.ToString(coords[0]) + " " + Convert.ToString(coords[1]) + " " + Convert.ToString(coords[2]);
        if (sparseMatrix.ContainsKey(key))
        {
            newVal = clump(neighbors, sparseMatrix[key], density);
        }
        return newVal;
    }

    //perform setChunkFromNeighbors on every cell in a chunk given a central cell
    public void regenChunk(int[] coords, int density)
    {
        for (int x = coords[0] - this.drawDistance; x <= this.drawDistance + coords[0]; x++)
        {
            for (int y = coords[1] - this.drawDistance; y <= this.drawDistance + coords[1]; y++)
            {
                for (int z = coords[2] - this.drawDistance; z <= this.drawDistance + coords[2]; z++)
                {
                    int[] c = { x, y, z };
                    string key = Convert.ToString(c[0]) + " " + Convert.ToString(c[1]) + " " + Convert.ToString(c[2]);
                    if (!isPopulatedEdited(c))
                    {                      
                        string value = setChunkFromNeighbors(c, density);
                        if (x == 0 && y == 0 && z == 0)
                        {
                            if (sparseMatrix.ContainsKey(key))
                            {
                                sparseMatrixEdited[key] = "Empty";
                            }
                            else
                            {
                                sparseMatrixEdited.Add(key, "Empty");
                            }
                        }
                        else
                        {
                            sparseMatrixEdited.Add(key, value);
                        }
                        string[] input = { key, sparseMatrixEdited[key] };
                        if (sparseMatrixEdited[key] == "blackHole" && blackHoleLimit > 0)
                        {
                            sparseMatrixEdited[key] = "Empty";
                        }
                        queue[tail] = input;
                        tail++;
                    }
                    if (manager.currentSpawnedObjects.ContainsKey(key))
                    {
                        //Debug.Log("has been pooled before");
                        if ((manager.currentSpawnedObjects[key] == false && manager.objectPool.ContainsKey(key)) && !blackHoleSpawned) // failing here
                        {
                            Debug.Log("respawning");
                            manager.objectPool[key].reSpawnObject();
                        }
                    }
                }
            }
        }
        return;
    }

    public void initiate()
    {
        relationships.Add("planet", "moon");
        relationships.Add("celestialCloud", "ufo");
        relationships.Add("asteroid", "asteroid");
        relationships.Add("moon", "shuttle");
        this.instantiate_startingGrid(this.viewDistance, this.seed, this.density);
        /*
        foreach (KeyValuePair<string, string> entry in sparseMatrix)
        {
            Debug.Log($"{entry.Key}: {entry.Value}");
        }
        */
    }

    public void redo()
    {
        this.sparseMatrix.Clear();
        this.sparseMatrixEdited.Clear();
        head = 0;
        tail = 0;
        blackHoleLimit = normalBlackHoleLimit;
        this.blackHoleSpawned = false;
    }

    public void Start()
    {
        blackHoleLimit = normalBlackHoleLimit;
        manager = this.GetComponent<placeObjects>();      
    }

}