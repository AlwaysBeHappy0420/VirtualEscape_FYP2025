using Unity.Cinemachine;
using UnityEngine;

[CreateAssetMenu(fileName = "SettingsSO", menuName = "Scriptable Objects/SettingsSO")]
public class SettingsSO : ScriptableObject
{
    [Header("Volume_PlaceHolder")]
    public int MasterVolume_PlaceHolder = 50;
    public int BGMVolume_PlaceHolder = 50;
    public int CharacterVolume_PlaceHolder = 50;
    public int SFXVolume_PlaceHolder = 50;

    [Header("Gameplay")]
    public float CameraMoveSpeed = 1.0f;
}
