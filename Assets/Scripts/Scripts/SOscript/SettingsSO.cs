using Unity.Cinemachine;
using UnityEngine;

[CreateAssetMenu(fileName = "SettingsSO", menuName = "Scriptable Objects/SettingsSO")]
public class SettingsSO : ScriptableObject
{
    [Header("Volume_PlaceHolder")]
    [Range(0,100)]
    public int MasterVolume = 50;
    [Range(0,100)]
    public int BGMVolume = 50;
    [Range(0,100)]
    public int SFXVolume = 50;

    [Header("Gameplay")]
    public float CameraMoveSpeed = 1.0f;
}
