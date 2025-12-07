using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        string levelname = SceneManager.GetActiveScene().name;
        switch(levelname)
        {
            case string n when levelname == "Tutorial":
            if(GameSaveData.GameProgression<= 0)GameSaveData.GameProgression = 0;
            break;
            
            case string n when levelname == "Level1Stage1":
            if(GameSaveData.GameProgression<= 1)GameSaveData.GameProgression = 1;
            break;

            case string n when levelname == "Level1Stage2":
            if(GameSaveData.GameProgression<= 2)GameSaveData.GameProgression = 2;
            break;

            case string n when levelname == "Level1Stage3":
            if(GameSaveData.GameProgression<= 3)GameSaveData.GameProgression = 3;
            break;

            case string n when levelname == "Level2Stage1":
            if(GameSaveData.GameProgression<= 4)GameSaveData.GameProgression = 4;
            break;

            case string n when levelname == "Level2Stage2":
            if(GameSaveData.GameProgression<= 5)GameSaveData.GameProgression = 5;
            break;

            case string n when levelname == "Level2Stage3":
            if(GameSaveData.GameProgression<= 6)GameSaveData.GameProgression = 6;
            break;

            case string n when levelname == "Level3Stage1":
            if(GameSaveData.GameProgression<= 7)GameSaveData.GameProgression = 7;
            break;

            case string n when levelname == "Level3Stage2":
            if(GameSaveData.GameProgression<= 8)GameSaveData.GameProgression = 8;
            break;
        }
        GameSceneManager.instance.stageInfo.LoadNextLevel();
    }
}
