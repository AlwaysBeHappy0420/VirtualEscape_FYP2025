using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelInfo : MonoBehaviour
{
    public levelInfo CurrentLevelInfo;

    [System.Serializable]
    public class levelInfo
    {
        public Level CurrentLevel;
        public Stage CurrentStage;
        public string CurrentLevelName;
        public string NextLevelName;
    }

    public enum Level
    {
        Tutorial = 0,
        Level1,
        Level2,
        Level3
    }

    public enum Stage
    {
        Stage1 = 0,
        Stage2,
        Stage3
    }

    void Start()
    {
        LoadLevelInfo();
    }

    public void LoadNextLevel()
    {
        if(SceneManager.GetActiveScene().name == "Level3Stage2")
        {
            SceneManager.LoadScene("Credit");
            return;
        }
        SceneManager.LoadScene(CurrentLevelInfo.NextLevelName);
    }

    public void LoadLevelInfo()
    {
        if(CurrentLevelInfo.CurrentLevel == Level.Tutorial)
        {
            CurrentLevelInfo.CurrentLevel = Level.Level1;
            CurrentLevelInfo.CurrentStage = Stage.Stage1;
            CurrentLevelInfo.CurrentLevelName = "Tutorial";
            CurrentLevelInfo.NextLevelName = CurrentLevelInfo.CurrentLevel.ToString() + CurrentLevelInfo.CurrentStage.ToString();
            return;
        }

        if (CurrentLevelInfo.CurrentStage != Stage.Stage3)
        {
            CurrentLevelInfo.CurrentLevelName = CurrentLevelInfo.CurrentLevel.ToString() + CurrentLevelInfo.CurrentStage.ToString();
            CurrentLevelInfo.CurrentStage++;
            CurrentLevelInfo.NextLevelName = CurrentLevelInfo.CurrentLevel.ToString() + CurrentLevelInfo.CurrentStage.ToString();
        }
        else
        {
            CurrentLevelInfo.CurrentLevelName = CurrentLevelInfo.CurrentLevel.ToString() + CurrentLevelInfo.CurrentStage.ToString();
            CurrentLevelInfo.CurrentLevel++;
            CurrentLevelInfo.CurrentStage = Stage.Stage1;
            CurrentLevelInfo.NextLevelName = CurrentLevelInfo.CurrentLevel.ToString() + CurrentLevelInfo.CurrentStage.ToString();
        }

        if(CurrentLevelInfo.CurrentLevel == Level.Level3 && CurrentLevelInfo.CurrentStage == Stage.Stage3)
        {
            Debug.Log("You have been in the last stage.");
            return;
        }
    }
}
