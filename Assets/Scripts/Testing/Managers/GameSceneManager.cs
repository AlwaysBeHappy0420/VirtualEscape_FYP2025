using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public StageInfo stageInfo;
    public EventInfo eventInfo;
    public CameraManager cameraManager;

    public SettingsSO settingsSO;
    //temporary
    public List<GameObject> newObjectList = new();

    [SerializeField]
    bool TestCamera = true;

    public static GameSceneManager instance;

    private void Awake()
    {
        instance = this;
        ExecuteEvents();
    }

    private void Update()
    {
        if(TestCamera)
        {
            cameraManager.SetCameraFollowStatus(true, newObjectList[0].transform);
        }
        else
        {
            cameraManager.SetCameraFollowStatus(false);
        }
        cameraManager.UpdateCameraStatus(newObjectList);
    }

    private void ExecuteEvents()
    {
        foreach(EventInfo.GameEvent events in eventInfo.EventsList)
        {
            eventInfo.ExecuteEvent(events);
        }
    }

    public void RefreshSceneSetting()
    {
        ExecuteEvents();
    }
}
