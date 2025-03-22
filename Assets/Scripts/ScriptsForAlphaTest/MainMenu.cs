using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private int SceneIndex;
    private void Awake()
    {
        SceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(SceneIndex +1 );
    }

    public void SettingMenu()
    {
        //Open Setting
    }

    public void InformationMenu()
    {
        //Open Information
    }
}
