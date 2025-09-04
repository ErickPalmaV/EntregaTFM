using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [SerializeField] private new Light light;
    [SerializeField] private float minIntensity = 0.5f;
    [SerializeField] private float maxIntensity = 200f;
    [SerializeField] private float flickerSpeed = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (light == null)
        {
            light = GetComponent<Light>();
        }
        InvokeRepeating(nameof(Flicker), 0f, flickerSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (light != null)
        {
            light.intensity = Random.Range(minIntensity, maxIntensity);
        }
    }

    private void Flicker()
    {
        float chance = Random.Range(0f, 1f);
        if (chance < flickerSpeed)
        {
            light.enabled = false;
        }
        else
        {
            light.enabled = true;
            light.intensity = Random.Range(minIntensity, maxIntensity);
        }
    }
}
