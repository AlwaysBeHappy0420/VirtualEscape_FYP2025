using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] Button Resume;
    [SerializeField] Button Settings;
    [SerializeField] Button MainMenu;

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Resume.onClick.AddListener(() => ResumeGame());
        Settings.onClick.AddListener(() => AddSettingsWindow());
        
    }

    void AddSettingsWindow()
    {
        Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/SettingsWindow"), transform);
    }

    void ResumeGame()
    {
        Destroy(this.gameObject, 1.0f);
        GameEventsManager.TriggerEvent("ResumeGame");
    }

}
