using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleButton2 : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] Sprite OkSprite;
    [SerializeField] Sprite TakOkSprite;
    bool Toggle = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        GameSaveData.instance.settingsSO.DontShowTutorial = !GameSaveData.instance.settingsSO.DontShowTutorial;
        Toggle = GameSaveData.instance.settingsSO.DontShowTutorial;
        if(Toggle) GetComponent<Image>().sprite = OkSprite;
        else GetComponent<Image>().sprite = TakOkSprite;
    }

    void Start()
    {
        Toggle = GameSaveData.instance.settingsSO.DontShowTutorial;
        if(Toggle) GetComponent<Image>().sprite = OkSprite;
        else GetComponent<Image>().sprite = TakOkSprite;
    }
}
