using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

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
    public float GameTextSpeedScale = 2;
    public bool HideCursorWhenInGame = false;
    public bool DontShowTutorial = false;
    public KeyCode Jumping = KeyCode.W;
    public KeyCode MovingLeft = KeyCode.A;
    public KeyCode MovingRight = KeyCode.D;



    [Header("Gameplay")]
    public float CameraMoveSpeed = 1.0f;
}
