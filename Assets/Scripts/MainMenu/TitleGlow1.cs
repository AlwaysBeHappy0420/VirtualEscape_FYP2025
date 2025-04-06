using UnityEngine;
using UnityEngine.UI;

public class TitleGlow1 : MonoBehaviour
{
    private Image targetImage1;      // Assign your UI Image in the inspector
    public float glowSpeed1 = 2f;   // Speed of the glow

    private Color originalColor1;
    private float minBrightness1 = 0f / 255f;
    private float maxBrightness1 = 1f;

    void Start()
    {
        if (targetImage1 == null)
            targetImage1 = GetComponent<Image>();

        originalColor1 = targetImage1.color;
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * glowSpeed1) + 1f) / 2f; // t goes from 0 to 1
        float brightness = Mathf.Lerp(minBrightness1, maxBrightness1, t);

        Color glowColor = new Color(
            originalColor1.r * brightness,
            originalColor1.g * brightness,
            originalColor1.b * brightness,
            originalColor1.a // preserve alpha
        );

        targetImage1.color = glowColor;
    }
}