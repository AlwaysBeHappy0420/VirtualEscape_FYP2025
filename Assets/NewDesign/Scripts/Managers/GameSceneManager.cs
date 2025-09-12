using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public StageInfo stageInfo;
    public EventInfo eventInfo;
    public CameraManager cameraManager;
    public SettingsSO gameSettingsSO;

    [Header("Camera Data")]
    public List<GameObject> PlayerGroundList = new();
    public List<GameObject> CorpseList = new();

    [SerializeField] bool CameraFollow = true;

    [Header("Layer Settings")]
    public LayerMask GroundLayer;
    public LayerMask ObstacleLayer;
    public LayerMask CorpseLayer;
    public LayerMask PlayerLayer;

    [Header("Achievement Info")]
    public int achievedBonusStar = 0;


    bool SmoothUpdateRequired = false;

    public static GameSceneManager instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        ExecuteEvents();
        PlayerGroundList.Add(GameObject.FindGameObjectWithTag("Player"));
    }

    private void Update()
    {
        if (CorpseList.Count > 0)
        {
            if (CameraFollow || SmoothUpdateRequired)
            {
                CameraFollow = false;
                CameraUpdate(true);
                SmoothUpdateRequired = false;
            }
        }
            else CameraFollow = true;
        

        if (!cameraManager.MovingInProgress && !SmoothUpdateRequired) CameraUpdate();
        
    }

    private void CameraUpdate(bool SmoothUpdate = false)
    {
        List<GameObject> followList = new();
        followList.AddRange(PlayerGroundList);
        followList.AddRange(CorpseList);
        cameraManager.SetCameraFollowStatus(CameraFollow, followList, SmoothUpdate);
    }

    public void SetCorpseList(GameObject o)
    {
        if (!CorpseList.Contains(o))
        {
            CorpseList.Add(o);
        }

        if (CorpseList.Count <= stageInfo.CorpseLimit) return;

        foreach (GameObject corpse in CorpseList)
        {
            CorpseList.Remove(corpse);
            Destroy(corpse);
            break;
        }
    }

    public void SetPlayerGroundList(GameObject gameObject)
    {
        if (!PlayerGroundList.Contains(gameObject))
        {
            PlayerGroundList.Add(gameObject);
        }

        if (PlayerGroundList.Count <= 2) return;

        foreach (GameObject @object in PlayerGroundList)
        {
            if (!@object.TryGetComponent<PlayerMovementScript>(out PlayerMovementScript component))
            {
                PlayerGroundList.Remove(@object);
                //SmoothUpdateRequired = true;
                break;
            }
        }

    }

    private void ExecuteEvents()
    {
        foreach (EventInfo.GameEvent events in eventInfo.EventsList)
        {
            eventInfo.ExecuteEvent(events);
        }
    }

    public void RefreshSceneSetting()
    {
        ExecuteEvents();
    }
}
