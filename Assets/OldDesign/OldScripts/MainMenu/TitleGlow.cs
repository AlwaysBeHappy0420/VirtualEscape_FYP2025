using UnityEngine;
using UnityEngine.UI;

public class TitleGlow : MonoBehaviour
{
    private Image targetImage;      // Assign your UI Image in the inspector
    public float glowSpeed = 2f;   // Speed of the glow

    private Color originalColor;
    private float minBrightness = 100f / 255f;
    private float maxBrightness = 1f;

    void Start()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        originalColor = targetImage.color;
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f; // t goes from 0 to 1
        float brightness = Mathf.Lerp(minBrightness, maxBrightness, t);

        Color glowColor = new Color(
            originalColor.r * brightness,
            originalColor.g * brightness,
            originalColor.b * brightness,
            originalColor.a // preserve alpha
        );

        targetImage.color = glowColor;
    }
}