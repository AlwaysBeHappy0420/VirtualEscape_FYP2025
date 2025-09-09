using System.Collections;
using UnityEngine;
using TMPro;

public class LevelName : MonoBehaviour
{
    [Header("UI Components")]
    public TextMeshProUGUI areaText;

    [Header("Text Settings")]
    public string areaName = "Mysterious Place";
    public float fadeInDuration = 1.0f;
    public float fadeOutDuration = 3.0f;
    public float displayDuration = 2.0f;

    private void Start()
    {
        areaText.text = areaName;
        areaText.alpha = 0;
        StartCoroutine(FadeAreaName());
    }

    IEnumerator FadeAreaName()
    {
        // Fade In
        float t = 0;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            areaText.alpha = Mathf.Lerp(0, 1, t / fadeInDuration);
            yield return null;
        }

        // Hold full opacity
        yield return new WaitForSeconds(displayDuration);

        // Fade Out
        t = 0;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            areaText.alpha = Mathf.Lerp(1, 0, t / fadeOutDuration);
            yield return null;
        }

        // Optional: disable after done
        gameObject.SetActive(false);
    }
}