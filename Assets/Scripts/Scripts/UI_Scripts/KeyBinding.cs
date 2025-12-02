using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KeyBinding : MonoBehaviour
{
    private Button button;
    public KeyToChange keyToChange;
    public GameObject Blocking;
    public enum KeyToChange
    {
        MoveLeft,
        MoveRight,
        Jump
    }

    private bool ChangeKeyOngoing = false;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(()=> PressedFunction());
    }

    void Update()
    {
        switch(keyToChange)
        {
            case KeyToChange.MoveLeft:
                GetComponentInChildren<TMP_Text>().text = GameSaveData.instance.settingsSO.MovingLeft.ToString();
                break;
            case KeyToChange.MoveRight:
                GetComponentInChildren<TMP_Text>().text = GameSaveData.instance.settingsSO.MovingRight.ToString();
                break;
            case KeyToChange.Jump:
                GetComponentInChildren<TMP_Text>().text = GameSaveData.instance.settingsSO.Jumping.ToString();
                break;
        }

        if(!ChangeKeyOngoing) return;

        foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
            {
                switch(keyToChange)
                {
                    case KeyToChange.MoveLeft:
                        GameSaveData.instance.settingsSO.MovingLeft = key;
                        break;
                    case KeyToChange.MoveRight:
                        GameSaveData.instance.settingsSO.MovingRight = key;
                        break;
                    case KeyToChange.Jump:
                        GameSaveData.instance.settingsSO.Jumping = key;
                        break;
                }
                Blocking.SetActive(false);
                ChangeKeyOngoing = false;
            }
        }
        
    }

    public void PressedFunction()
    {
        Blocking.SetActive(true);
        StartCoroutine(WaitForSecondsToStart());
    }

    IEnumerator WaitForSecondsToStart()
    {
        yield return new WaitForSeconds(0.5f);
        ChangeKeyOngoing = true;
    }
}
