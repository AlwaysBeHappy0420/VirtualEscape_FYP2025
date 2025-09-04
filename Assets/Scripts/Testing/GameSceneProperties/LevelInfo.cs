using JetBrains.Annotations;
using UnityEngine;

public class LevelInfo : MonoBehaviour
{
    public levelInfo CurrentLevelInfo;

    [System.Serializable]
    public class levelInfo
    {
        public Level CurrentLevel;
        public Stage CurrentStage;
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

    public void LoadNextLevel()
    {
        if(CurrentLevelInfo.CurrentLevel == Level.Tutorial)
        {
            CurrentLevelInfo.CurrentLevel = Level.Level1;
            CurrentLevelInfo.CurrentStage = Stage.Stage1;
            CurrentLevelInfo.NextLevelName = CurrentLevelInfo.CurrentLevel.ToString() + "_" + CurrentLevelInfo.CurrentStage.ToString();
            Debug.Log(CurrentLevelInfo.NextLevelName);
            return;
        }

        if (CurrentLevelInfo.CurrentStage != Stage.Stage3)
        {
            CurrentLevelInfo.CurrentStage++;
        }
        else
        {
            CurrentLevelInfo.CurrentLevel++;
            CurrentLevelInfo.CurrentStage = 0;
        }

        if(CurrentLevelInfo.CurrentLevel == Level.Level3 && CurrentLevelInfo.CurrentStage == Stage.Stage3)
        {
            Debug.LogError("You have been in the last stage. You Should not use this function");
            return;
        }

        CurrentLevelInfo.NextLevelName = CurrentLevelInfo.CurrentLevel.ToString() + "_" + CurrentLevelInfo.CurrentStage.ToString();
        Debug.Log(CurrentLevelInfo.NextLevelName);
    }
}
