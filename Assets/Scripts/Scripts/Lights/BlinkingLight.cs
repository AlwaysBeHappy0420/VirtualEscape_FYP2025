using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class BlinkingLight : MonoBehaviour
{
    new Light2D light;
    float timer = 0.0f;
    float BlinkingGap = 1.0f;

    void Awake()
    {
        light = GetComponent<Light2D>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer <= BlinkingGap)
        {
            light.intensity = Random.Range(1, 2);
        }
        else
        {
            light.intensity = 0.0f;
            if(timer >= BlinkingGap + 0.5f)
            {
                timer = 0.0f;
                BlinkingGap = Random.Range(5.0f, 10.0f);
            }
        }
    }
}
