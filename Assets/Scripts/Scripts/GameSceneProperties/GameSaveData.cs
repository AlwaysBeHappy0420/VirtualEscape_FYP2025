using System.Collections.Generic;
using UnityEngine;

public class GameSaveData : MonoBehaviour
{

    [Header("Conversation Option")]
    public static bool STEVE_OPENED_UP = false;
    public static bool STEVE_JOKE = true;
    public static bool STEVE_GUARD = false;

    public static int GameProgression = 8;

    public static List<string> CollectedSkull = new();

    public static Dictionary<string, int> LevelDialogueSelection = new();

    [Header("Game Sound Controller")]
    public List<AudioSource> BGMList;
    public List<AudioSource> SFXList;
    public SettingsSO settingsSO;

    public static GameSaveData instance;

    void Awake()
    {
        instance = this;
        settingsSO = Resources.Load<SettingsSO>("ProjectSO/GameSO/GameSettingsSO");
    }
    public void RefreshBGMSourceVolume()
    {
        if(BGMList == null) return;
        foreach(AudioSource source in BGMList)
        {
            source.volume = (float)settingsSO.BGMVolume * (float)settingsSO.MasterVolume / 10000.0f;
        }
    }
    public void RefreshSFXSourceVolume()
    {
        if(SFXList == null) return;
        foreach(AudioSource source in SFXList)
        {
            if(source == null) continue;
            source.volume = (float)settingsSO.SFXVolume * (float)settingsSO.MasterVolume / 10000.0f;
        }
    }

}
