using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button Play;
    [SerializeField] Button Levels;
    [SerializeField] Button Quit;
    [SerializeField] Button Settings;
    [SerializeField] Button Credit;


    void Start()
    {
        Play.onClick.AddListener(() => PlayGame());
        Levels.onClick.AddListener(() => LevelSelection());
        Quit.onClick.AddListener(() => QuitAction());
        Settings.onClick.AddListener(() => OpenSetting());
        Credit.onClick.AddListener(() => CreditMenu());
    }

    void PlayGame()
    {
        SceneManager.LoadScene("Level1Stage1");
    }

    void LevelSelection()
    {
        Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/LevelSelect"),GameObject.FindGameObjectWithTag("MainCanvas").transform);
    }

    void QuitAction()
    {
        Application.Quit();
    }

    void OpenSetting()
    {
        Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/SettingsWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
    }
    
    void CreditMenu()
    {
        //empty
    }
}
