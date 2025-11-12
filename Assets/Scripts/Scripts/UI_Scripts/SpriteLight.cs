using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SpriteLight : MonoBehaviour
{
    new Light2D light;

    void Awake()
    {
        light = GetComponentInChildren<Light2D>();
    }
    void Update()
    {
        light.lightCookieSprite = GetComponentInChildren<SpriteRenderer>().sprite;
    }
}
