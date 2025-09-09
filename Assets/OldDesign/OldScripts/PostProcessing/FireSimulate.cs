using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FireSimulate : MonoBehaviour
{
    private Volume PostProcessing;
    private LensDistortion FireSim;
    private bool Increasing = false;

    private void Awake()
    {
        PostProcessing = GetComponent<Volume>();
        PostProcessing.profile.TryGet<LensDistortion>(out FireSim);
        FireSim.intensity.value = -1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        FireSim.xMultiplier.value = 0.0f;
        if (FireSim.intensity.value <= -0.2f)
            Increasing = true;
        else if (FireSim.intensity.value >= 0.2f)
            Increasing = false;

        if(Increasing)
        {
            FireSim.intensity.value += Time.deltaTime;
        }
        else
        {
            FireSim.intensity.value -= Time.deltaTime;
        }
    }
}
