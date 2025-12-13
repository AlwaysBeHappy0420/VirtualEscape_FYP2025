using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] Button Resume;
    [SerializeField] Button Settings;
    [SerializeField] Button MainMenu;
    [SerializeField] Button Restart;

    void OnEnable()
    {
        Resume.onClick.AddListener(() => ResumeGame());
        Settings.onClick.AddListener(() => AddSettingsWindow());
        MainMenu.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        Restart.onClick.AddListener(()=> Restartgame());
        
    }

    void AddSettingsWindow()
    {
        Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/SettingsWindow"), transform);
    }

    void Restartgame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ResumeGame()
    {
        Destroy(this.gameObject, 1.0f);
        GameEventsManager.TriggerEvent("ResumeGame");
        GameSceneManager.instance.GamePaused = false;
    }

}
