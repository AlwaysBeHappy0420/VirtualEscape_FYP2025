using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class controlling : MonoBehaviour
{
    Volume postprocess;
    ChromaticAberration chromatic;
    private bool increasing = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        postprocess = GetComponent<Volume>();
        postprocess.profile.TryGet<ChromaticAberration>(out chromatic);
    }

    // Update is called once per frame
    void Update()
    {
        if(chromatic.intensity.value <= 0.0f)
        {
            increasing = true;
        }
        else if (chromatic.intensity.value >= 0.2f)
        {
            increasing = false;
        }

        if(increasing) chromatic.intensity.value += Time.deltaTime * 0.5f;
        else chromatic.intensity.value -= Time.deltaTime * 0.5f;
    }
}
