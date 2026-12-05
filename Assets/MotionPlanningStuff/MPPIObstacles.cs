using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

//For storing a buffer of object collision info
[System.Serializable]
public struct objectCollisionInfo
{
    public Vector3 position;
    public float radius;
    public objectCollisionInfo(float radius, Vector3 position)
    {
        this.position = position;
        this.radius = radius;
    }
}

public class MPPIObstacles : MonoBehaviour
{
    [Header("References")]
    [SerializeField] placeObjects objectManager;
    [SerializeField] generateSpace spaceGenerator;
    [Header("epsilon settings for collision checking")]
    [SerializeField] float eps = 0.00001f;
    [Header("Debug Data")]
    [SerializeField] String objType = "";
    [SerializeField] float distance = 0;
    [SerializeField] Vector3 pos = Vector3.zero;
    [SerializeField] float radius = 0;
    [SerializeField] Vector3 objPos = Vector3.zero;
    [SerializeField] Transform agent;
    [Header("Data Collection Settings")]
    [SerializeField] List<GameObject> objects = new List<GameObject>();
    [SerializeField] bool useStaticData = false;

    [Header("This is read only btw")]
    [SerializeField] List<objectCollisionInfo> obstacleBuffer = new List<objectCollisionInfo>();

    private const float BIGFLOAT = float.MaxValue;
    private Dictionary<int, float> radiusCache = new Dictionary<int, float>();

    public void InvalidateRadius(GameObject obj)
    {
        radiusCache.Remove(obj.GetInstanceID());
    }

    public void ClearRadiusCache()
    {
        radiusCache.Clear();
    }

    void OnEnable()
    {
        placeObjects.OnObjectRemoved += InvalidateRadius;
    }

    void OnDisable()
    {
        placeObjects.OnObjectRemoved -= InvalidateRadius;
    }

    //visualize linking line
    private void OnDrawGizmos()
    {
        if (pos == Vector3.zero) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(objPos, radius);
        Gizmos.DrawLine(agent.position, pos);
    }

    float GetCachedRadius(GameObject obj)
    {
        int id = obj.GetInstanceID();
        if (!radiusCache.TryGetValue(id, out float r))
        {
            r = GetBoundingSphereRadius(obj, eps);
            radiusCache[id] = r;
        }
        return r;
    }

    public List<objectCollisionInfo> GetObjectList(Vector3 agentPos, float maxRange)
    {
        FetchClosestObstacles(agentPos, useStaticData ? BIGFLOAT : maxRange, true, useStaticData);
        return obstacleBuffer;
    }

    public void FetchClosestObstacles(Vector3 agentPos, float maxRange, bool fetchAll = false, bool staticData = false)
    {
        float closestDist = BIGFLOAT;
        string currentObjType = "";
        Vector3 currentPos = Vector3.zero;
        float bestRad = 0;
        Vector3 bestObjPos = Vector3.zero;

        obstacleBuffer.Clear();

        if (staticData)
        {
            foreach (GameObject currentObj in objects)
            {
                Vector3 c = currentObj.transform.position;
                if (Vector3.Distance(agentPos, c) > maxRange) continue;

                float r = GetCachedRadius(currentObj);
                float distToAgent = Vector3.Distance(agentPos, c) - r;

                if (distToAgent > 0 && distToAgent < closestDist)
                {
                    closestDist = distToAgent;
                    currentPos = c + (agentPos - c).normalized * r;
                    bestRad = r;
                    bestObjPos = c;
                }

                if (fetchAll) obstacleBuffer.Add(new objectCollisionInfo(r, c));
            }
        }
        else
        {
            foreach (var kvp in objectManager.objectPool)
            {
                var obj = kvp.Value;
                GameObject currentObj = obj.actualObject;

                if (currentObj == null) continue;
                if (obj.type == "Empty") continue;
                if (obj.type == "ufo") continue;

                Vector3 c = currentObj.transform.position;
                if (Vector3.Distance(agentPos, c) > maxRange) continue;

                float r = GetCachedRadius(currentObj);
                float distToAgent = Vector3.Distance(agentPos, c) - r;

                if (distToAgent > 0 && distToAgent < closestDist)
                {
                    closestDist = distToAgent;
                    currentObjType = obj.type;
                    currentPos = c + (agentPos - c).normalized * r;
                    bestRad = r;
                    bestObjPos = c;
                }

                if (fetchAll) obstacleBuffer.Add(new objectCollisionInfo(r, c));
            }
        }

        objType = currentObjType;
        distance = closestDist;
        pos = currentPos;
        radius = bestRad;
        objPos = bestObjPos;
    }

    // Fetches the radius of a gameobject's bounding sphere
    public static float GetBoundingSphereRadius(GameObject celestialObj, float epsilon)
    {
        Renderer[] renderers = celestialObj.GetComponentsInChildren<Renderer>();
        float maxExtent = 0f;
        foreach (Renderer r in renderers)
        {
            Bounds localBounds = r.localBounds;
            Vector3 scale = r.transform.lossyScale;

            float scaledExtent = Mathf.Max(
                localBounds.extents.x * Mathf.Abs(scale.x),
                localBounds.extents.y * Mathf.Abs(scale.y),
                localBounds.extents.z * Mathf.Abs(scale.z)
            );

            maxExtent = Mathf.Max(maxExtent, scaledExtent);
        }

        return maxExtent;
    }
}