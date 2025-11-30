using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(SceneManager.GetActiveScene().name == "Level3Stage2")
        {
            SceneManager.LoadScene("Credit");
            return;
        }
        SceneManager.LoadScene(GameSceneManager.instance.stageInfo.CurrentLevelInfo.NextLevelName);
        string levelname = SceneManager.GetActiveScene().name;
        switch(levelname)
        {
            case string n when levelname == "Tutorial":
            GameSaveData.GameProgression = 0;
            break;
            
            case string n when levelname == "Level1Stage1":
            GameSaveData.GameProgression = 1;
            break;

            case string n when levelname == "Level1Stage2":
            GameSaveData.GameProgression = 2;
            break;

            case string n when levelname == "Level1Stage3":
            GameSaveData.GameProgression = 3;
            break;

            case string n when levelname == "Level2Stage1":
            GameSaveData.GameProgression = 4;
            break;

            case string n when levelname == "Level2Stage2":
            GameSaveData.GameProgression = 5;
            break;

            case string n when levelname == "Level2Stage3":
            GameSaveData.GameProgression = 6;
            break;

            case string n when levelname == "Level3Stage1":
            GameSaveData.GameProgression = 7;
            break;

            case string n when levelname == "Level3Stage2":
            GameSaveData.GameProgression = 8;
            break;
        }
    }
}
