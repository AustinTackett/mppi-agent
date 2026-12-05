using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;


[BurstCompile]
struct NoiseJob : IJobParallelFor
{
    public NativeArray<float3> noise;
    public float mean;
    public float stdDev;
    public uint seed;

    public void Execute(int i)
    {
        var rng = new Unity.Mathematics.Random(seed + (uint)i + 1);
        float u1 = math.max(rng.NextFloat(), 1e-6f);
        float u2 = rng.NextFloat();
        float u3 = math.max(rng.NextFloat(), 1e-6f);
        float u4 = rng.NextFloat();
        float u5 = math.max(rng.NextFloat(), 1e-6f);
        float u6 = rng.NextFloat();
        noise[i] = new float3(
            mean + stdDev * math.sqrt(-2f * math.log(u1)) * math.cos(2f * math.PI * u2),
            mean + stdDev * math.sqrt(-2f * math.log(u3)) * math.cos(2f * math.PI * u4),
            mean + stdDev * math.sqrt(-2f * math.log(u5)) * math.cos(2f * math.PI * u6));
    }
}

public class MPPIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] MPPIObstacles obstacles;
    [SerializeField] Transform player;
    [SerializeField] Rigidbody rb;
    [SerializeField] ComputeShader mppiShader;

    private ComputeBuffer obstacleBuffer;
    private ComputeBuffer actionsBuffer;
    private ComputeBuffer trajectoryNoiseBuffer;
    private ComputeBuffer costBuffer;

    [Header("MPPI Parameters")]
    [SerializeField] public int numTrajectories = 1024; 
    [SerializeField] private int numSteps = 32;   
    [SerializeField] private int maxObstacles = 256;
    [SerializeField] private float collisionRadius = 0.1f;

    [Header("Action Perturbations")]
    [SerializeField] private float initActionVelocity = 0.01f;
    [SerializeField] private float maxVelocity = 0.5f;
    [SerializeField] private float guassianStdDev = 0.05f;
    [SerializeField] private float guassianMean = 0.0f;

    [Header("Cost Weights")]
    [SerializeField] private float goalWeight = 1.0f;
    [SerializeField] private float actionWeight = 1.0f;
    [SerializeField] private float obstacleWeight = 100.0f;
    [SerializeField] private float terminalVelocityWeight = 0.7f;
    [SerializeField] private float softMaxTemperature = 2.0f;

    [Header("Thread Parameters")]
    [SerializeField] private int groupSize = 32;

    [Header("Agent Terminal Velocity")]
    [SerializeField] private float offsetTarget = 0.1f;
    [SerializeField] private float beginSlowdownDistance = 1.0f;

    struct Sphere
    {
        public Vector3 p;
        public float r;

        public Sphere(Vector3 p, float r)
        {
            this.p = p;
            this.r = r;
        }
    }

    struct Action
    {
        public Vector3 dV;
        public float dT;
        public Action(Vector3 dV, float dT)
        {
            this.dV = dV;
            this.dT = dT;
        }
    }

    private Sphere[]  obstacleData;
    private Action[]  actionsData;
    private Vector3[] trajectoryNoiseData;
    private float[] costsData;
    private int kernel;
    private NativeArray<float3> nativeNoise;
    private System.Random seedGen = new System.Random();


    Action initAction(Vector3 agentPos, Vector3 playerPos)
    {
        Vector3 dV = (playerPos - agentPos).normalized * initActionVelocity;
        float   dT = Time.fixedDeltaTime;
        return new Action(dV, dT);
    }
    Action nominalAction()
    {
        Vector3 dV = Vector3.zero;
        float   dT = Time.fixedDeltaTime;
        return new Action(dV, dT);
    }

    // https://stackoverflow.com/questions/218060/random-gaussian-variables
    // https://en.wikipedia.org/wiki/Box%E2%80%93Muller_transform 
    float gaussian(float mean, float stdDev)
    {
        float u1 = Mathf.Max(UnityEngine.Random.value, 1e-6f);
        float u2 = UnityEngine.Random.value;
        float z = Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
        return mean + stdDev * z;
    }

    void Awake()
    {
        nativeNoise = new NativeArray<float3>(numTrajectories * numSteps, Allocator.Persistent);
        int actionStride = System.Runtime.InteropServices.Marshal.SizeOf(typeof(Action));
        int sphereStride = System.Runtime.InteropServices.Marshal.SizeOf(typeof(Sphere));

        obstacleBuffer = new ComputeBuffer(maxObstacles, sphereStride);
        actionsBuffer = new ComputeBuffer(numSteps, actionStride);
        trajectoryNoiseBuffer = new ComputeBuffer(numTrajectories * numSteps, sizeof(float)*3);
        costBuffer = new ComputeBuffer(numTrajectories, sizeof(float));
        
        costsData = new float[numTrajectories];
        obstacleData = new Sphere[maxObstacles];
        actionsData = new Action[numSteps];
        trajectoryNoiseData = new Vector3[numSteps*numTrajectories];
        
        kernel = mppiShader.FindKernel("SampleTrajectories");
    }

    void Start()
    {
        Vector3 playerPos = player.position;
        Vector3 agentPos  = rb.position;
        for (int i = 0; i < numSteps; i++)
        {
            actionsData[i] = initAction(agentPos, playerPos);
        }
        actionsBuffer.SetData(actionsData);
    }

    void FixedUpdate()
    {
        //Fetch obstacle data
        float maxRange = maxVelocity * numSteps * Time.fixedDeltaTime * 3f;
        List<objectCollisionInfo> fetchedObstacles = obstacles.GetObjectList(rb.position, maxRange);
        int obstacleCount = Mathf.Min(fetchedObstacles.Count, maxObstacles);
        for (int i = 0; i < obstacleCount; i++)
        {
            obstacleData[i].p = fetchedObstacles[i].position;
            obstacleData[i].r = fetchedObstacles[i].radius;
        }

        // Generate noise
        var noiseJob = new NoiseJob
        {
            noise = nativeNoise,
            mean = guassianMean,
            stdDev = guassianStdDev,
            seed = (uint)seedGen.Next()
        };
        noiseJob.Schedule(nativeNoise.Length, 64).Complete();
        trajectoryNoiseBuffer.SetData(nativeNoise);

        obstacleBuffer.SetData(obstacleData);
        actionsBuffer.SetData(actionsData);

        // Take previous action set and shift them to current time
        Vector3 agentPos  = rb.position;
        Vector3 agentVel  = rb.velocity;
        Vector3 playerPos = player.position;
        
        mppiShader.SetBuffer(kernel, "obstacles", obstacleBuffer);
        mppiShader.SetBuffer(kernel, "initActions", actionsBuffer);
        mppiShader.SetBuffer(kernel, "trajectoryNoise", trajectoryNoiseBuffer);
        mppiShader.SetBuffer(kernel, "trajectoryCosts", costBuffer);

        mppiShader.SetFloat("goalWeight", goalWeight);
        mppiShader.SetFloat("actionWeight", actionWeight);
        mppiShader.SetFloat("obstacleWeight", obstacleWeight);
        mppiShader.SetFloat("terminalVelocityWeight", terminalVelocityWeight);

        mppiShader.SetInt("numSteps", numSteps);
        mppiShader.SetInt("numObstacles", obstacleCount); 
        mppiShader.SetInt("numTrajectories", numTrajectories);

        mppiShader.SetFloat("offsetTarget", offsetTarget);
        mppiShader.SetFloat("beginSlowdownDistance", beginSlowdownDistance);

        mppiShader.SetFloat("initStdDev", guassianStdDev);
        mppiShader.SetFloat("initMean", guassianMean);

        mppiShader.SetVector("p0", agentPos);
        mppiShader.SetVector("v0", agentVel);
        mppiShader.SetFloat("r0", collisionRadius);
        mppiShader.SetVector("goal", playerPos);

        //run compute shader
        mppiShader.Dispatch(kernel, Mathf.CeilToInt(numTrajectories / (float)groupSize), 1, 1);

        //readback compute shader
        costBuffer.GetData(costsData);

        //apply weights to create action set
        float totalCost = 0;
        float minCost = costsData.Min();

        for(int i = 0; i < costsData.Length; i++)
        {
            totalCost += Mathf.Exp(-1 * (1/softMaxTemperature) * (costsData[i]-minCost));
        }

        for (int i = 0; i < numTrajectories; i++)
        {
            float trajectoryCost = Mathf.Exp(-1 * (1 / softMaxTemperature) * (costsData[i] - minCost));
            float trajectoryWeight = trajectoryCost / totalCost;
            for (int j = 0; j < numSteps; j++)
            {
                float3 n = nativeNoise[i * numSteps + j];
                actionsData[j].dV += trajectoryWeight * new Vector3(n.x, n.y, n.z);
            }
        }

        //apply controls to agent
        float agentDist = (playerPos - agentPos).magnitude;
        if (actionsData.Length > 0)
        {
            rb.velocity += actionsData[0].dV;
            rb.velocity = agentDist > offsetTarget ? Vector3.ClampMagnitude(rb.velocity, maxVelocity) : Vector3.zero;
        }

        //prepare current control sequence to be next time step's nominal control sequence
        
        for (int i = 0; i < (numSteps-1); i++)
        {
            actionsData[i] = actionsData[i+1];
        }
        if ( numSteps > 0) 
        { 
            actionsData[numSteps-1] = nominalAction(); 
        } 

        //Test readback obstacle data to make sure it is passing correctly
        //Sphere[] debugObstacles = new Sphere[maxObstacles];
        //obstacleBuffer.GetData(debugObstacles);
        //Debug.Log($"GPU obstacle[0]: pos={debugObstacles[0].p}, r={debugObstacles[0].r}");
    }

    void OnDestroy()
    {
        obstacleBuffer?.Release();
        actionsBuffer?.Release();
        trajectoryNoiseBuffer?.Release();
        costBuffer?.Release();
        nativeNoise.Dispose();
    }
}
