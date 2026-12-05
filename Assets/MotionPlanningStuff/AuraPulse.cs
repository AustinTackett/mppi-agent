using UnityEngine;

public class AuraPulse : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Renderer auraRenderer;

    [Header("Scale Pulse")]
    [SerializeField] float baseScale = 1f;
    [SerializeField] float scaleAmplitude = 0.06f;
    [SerializeField] float pulseSpeed = 1.4f;

    [Header("Emission Flicker")]
    [SerializeField] Color emissionColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] float emissionMin = 0.4f;
    [SerializeField] float emissionMax = 1.2f;
    [SerializeField] float flickerSpeed = 2f;
    [SerializeField] float flickerNoise = 8f;     
    [SerializeField] gunFire gunOne;
    [SerializeField] gunFire gunTwo;

    private Material _auraMat;
    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        _auraMat = auraRenderer.material;
        _auraMat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        PulseScale();
        FlickerEmission();
    }

    void PulseScale()
    {
        float pulse = Mathf.Sin(Time.time * pulseSpeed * Mathf.PI * 2f);
        float scale = baseScale + pulse * scaleAmplitude;
        auraRenderer.transform.localScale = Vector3.one * scale;
    }

    void FlickerEmission()
    {
        float t = Time.time;
        float flicker = Mathf.Sin(t * flickerSpeed * Mathf.PI * 2f) * 0.5f + Mathf.Sin(t * flickerSpeed * flickerNoise * Mathf.PI * 2f) * 0.5f;
        flicker = flicker * 0.5f + 0.5f;  
        float intensity = Mathf.Lerp(emissionMin, emissionMax, flicker);
        _auraMat.SetColor(EmissionColorID, emissionColor * intensity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            gunOne.isInAura = true;
            gunTwo.isInAura = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            gunOne.isInAura = false;
            gunTwo.isInAura = false;
        }
    }
}