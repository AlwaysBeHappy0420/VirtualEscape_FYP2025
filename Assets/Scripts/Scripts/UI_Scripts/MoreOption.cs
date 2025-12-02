using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoreOption : MonoBehaviour
{
    [SerializeField] Button CloseButton;
    [SerializeField] TMP_Text ShowText;
    [SerializeField] TMP_Text SpeedText;
    [SerializeField] Slider ScaleSlider;

    char[] chars;
    Coroutine TextSpeed;
    bool TextShowOngoing = false;

    void Start()
    {
        chars = ShowText.text.ToCharArray();

        CloseButton.onClick.AddListener(()=> Close());
    }

    void Update()
    {
        ScaleSlider.value = GameSaveData.instance.settingsSO.GameTextSpeedScale;
        if(ScaleSlider.value == 0) SpeedText.text = "Instant";
        else SpeedText.text = "" + (6 - GameSaveData.instance.settingsSO.GameTextSpeedScale) + "x";
    }

    public void SliderValue(float value)
    {
        if(value == 0) GameSaveData.instance.settingsSO.GameTextSpeedScale = 0.01f;
        else  GameSaveData.instance.settingsSO.GameTextSpeedScale = value;
        if(TextShowOngoing) StopCoroutine(TextSpeed);

        TextSpeed = StartCoroutine(TextSpeedShowCase());
        
    }

    IEnumerator TextSpeedShowCase()
    {
        TextShowOngoing = true;

        ShowText.text = "";
        float time =  GameSaveData.instance.settingsSO.GameTextSpeedScale/chars.Length;
        for(int i = 0;i<chars.Length;i++)
        {
            ShowText.text += chars[i];
            yield return new WaitForSeconds(time);
        }

        TextShowOngoing = false;

    }
    void Close()
    {
        Destroy(gameObject);
    }
}
