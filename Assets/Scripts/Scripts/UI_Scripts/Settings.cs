using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] Button BackButton;
    [SerializeField] Slider MasterSlider;
    [SerializeField] Slider BGMSlider;
    [SerializeField] Slider SFXSlider;
    [SerializeField] Button TutorialButton;
    [SerializeField] Button MoreOptionButton;
    Animator animator;
    void OnEnable()
    {
        animator = GetComponent<Animator>();
        BackButton.onClick.AddListener(() => Close());
        MoreOptionButton.onClick.AddListener(()=> MoreOption());
        TutorialButton.onClick.AddListener(()=> LoadTutorial());
        MasterSlider.value = GameSaveData.instance.settingsSO.MasterVolume;
        BGMSlider.value = GameSaveData.instance.settingsSO.BGMVolume;
        SFXSlider.value = GameSaveData.instance.settingsSO.SFXVolume;
    }

    IEnumerator WaitForInstance()
    {
        yield return new WaitUntil(()=> GameSaveData.instance != null);
        MasterSlider.value = GameSaveData.instance.settingsSO.MasterVolume;
        BGMSlider.value = GameSaveData.instance.settingsSO.BGMVolume;
        SFXSlider.value = GameSaveData.instance.settingsSO.SFXVolume;
    }

    void Close()
    {
        animator.SetTrigger("Close");
        Destroy(this.gameObject, 1.0f);
    }

    public void MasterSliderValue(float volume)
    {
        GameSaveData.instance.settingsSO.MasterVolume = (int)volume;
        GameSaveData.instance.RefreshBGMSourceVolume();
        GameSaveData.instance.RefreshSFXSourceVolume();
    }

    public void BGMSliderValue(float volume)
    {
        GameSaveData.instance.settingsSO.BGMVolume = (int)volume;
        GameSaveData.instance.RefreshBGMSourceVolume();
    }

    public void SFXSliderValue(float volume)
    {
        GameSaveData.instance.settingsSO.SFXVolume = (int)volume;
        GameSaveData.instance.RefreshSFXSourceVolume();
    }

    public void LoadTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void MoreOption()
    {
        Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/MoreOption"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
    }
}
