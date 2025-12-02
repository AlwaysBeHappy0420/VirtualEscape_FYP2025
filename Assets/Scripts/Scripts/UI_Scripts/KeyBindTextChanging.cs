using TMPro;
using UnityEngine;

public class KeyBindTextChanging : MonoBehaviour
{
    public KeyToChange keyToChange;
    public enum KeyToChange
    {
        MoveLeft,
        MoveRight,
        Jump
    }

    void Update()
    {
        switch(keyToChange)
        {
            case KeyToChange.MoveLeft:
                GetComponent<TMP_Text>().text = GameSaveData.instance.settingsSO.MovingLeft+" = Move Left";
                break;
            case KeyToChange.MoveRight:
                GetComponent<TMP_Text>().text = GameSaveData.instance.settingsSO.MovingRight + " = Move Right";
                break;
            case KeyToChange.Jump:
                GetComponent<TMP_Text>().text = GameSaveData.instance.settingsSO.Jumping + " = Jump";
                break;
        }
    }

}
