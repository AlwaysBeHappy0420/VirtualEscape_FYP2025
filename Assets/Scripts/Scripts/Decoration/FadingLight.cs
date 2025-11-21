using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FadingLight : MonoBehaviour
{
    float a = 1.0f;
    [SerializeField] float speed = 0.5f;
    bool reducing = true;
    void Update()
    {
        if(a>=1)
        {
            reducing =true;
        }
        else if(a<=0) reducing = false;

        if(reducing) a-= Time.deltaTime * speed;
        else a+= Time.deltaTime * speed;
        Light2D light = GetComponent<Light2D>();
        light.color = new Color(light.color.r,light.color.g,light.color.b,a);
        
    }
}
