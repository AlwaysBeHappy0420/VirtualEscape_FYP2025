using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour,IPointerDownHandler
{
    [SerializeField] Sprite OkSprite;
    [SerializeField] Sprite TakOkSprite;
    bool Toggle = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        GameSaveData.instance.settingsSO.HideCursorWhenInGame = !GameSaveData.instance.settingsSO.HideCursorWhenInGame;
        Toggle = GameSaveData.instance.settingsSO.HideCursorWhenInGame;
        if(Toggle) GetComponent<Image>().sprite = OkSprite;
        else GetComponent<Image>().sprite = TakOkSprite;
    }

    void Start()
    {
        Toggle = GameSaveData.instance.settingsSO.HideCursorWhenInGame;
        if(Toggle) GetComponent<Image>().sprite = OkSprite;
        else GetComponent<Image>().sprite = TakOkSprite;
    }
}
