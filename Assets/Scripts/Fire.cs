using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float currrentIntensity = 1.0f;
    private float[] startIntensity = new float[0];
    [SerializeField] private ParticleSystem[] firePS = new ParticleSystem[0];
    void Start()
    {
        startIntensity = new float[firePS.Length];
        for (int i = 0; i < firePS.Length; i++)
        {
            startIntensity[i] = firePS[i].emission.rateOverTime.constant;
        }
    }
    private void Update()
    {
        // ChangeIntensity();
    }
    public bool TryExtinguish(float amount)
    {
        currrentIntensity -= amount;
        
        ChangeIntensity();

        return currrentIntensity <= 0;
    }
    private void ChangeIntensity()
    {
        for (int i = 0; i < firePS.Length; i++)
        {
            var emission = firePS[i].emission;
            emission.rateOverTime = currrentIntensity * startIntensity[i];
        }

    }
}
