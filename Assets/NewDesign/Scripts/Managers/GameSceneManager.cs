using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public StageInfo stageInfo;
    public EventInfo eventInfo;
    public CameraManager cameraManager;

    public SettingsSO gameSettingsSO;
    //temporary
    [Header("Camera Data")]
    public List<GameObject> newObjectList = new();
    [SerializeField] bool CameraFollow = true;

    public static GameSceneManager instance;

    private void Awake()
    {
        instance = this;
        ExecuteEvents();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && !cameraManager.MovingInProgress && PlayerMovementScript.instance.GetComponent<Rigidbody2D>().linearVelocity == Vector2.zero)
        {
            
            CameraFollow = !CameraFollow;
            cameraManager.SetCameraFollowStatus(CameraFollow, newObjectList, true);
        }

        if(!cameraManager.MovingInProgress)
        {
            cameraManager.SetCameraFollowStatus(CameraFollow, newObjectList);
        }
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
