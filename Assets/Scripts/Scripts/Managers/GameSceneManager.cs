using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public StageInfo stageInfo;
    public EventInfo eventInfo;
    public CameraManager cameraManager;
    public SettingsSO gameSettingsSO;

    [Header("Game Info")]
    public bool GameStarted = false;
    public bool GamePaused = false;
    public bool PausedAction = false;

    [Header("Camera Data")]
    public List<GameObject> PlayerGroundList = new();
    public List<GameObject> CorpseList = new();

    [SerializeField] bool CameraFollow = true;

    [Header("Layer Settings")]
    public LayerMask GroundLayer;
    public LayerMask ObstacleLayer;
    public LayerMask CorpseLayer;
    public LayerMask PlayerLayer;
    public LayerMask SpikeLayer;
    public int GroundLayerIndex { get; private set; }
    public int ObstacleLayerIndex { get; private set; }
    public int CorpseLayerIndex { get; private set; }
    public int PlayerLayerIndex { get; private set; }
    public PhysicsMaterial2D rough;
    public PhysicsMaterial2D slippery;
    public PhysicsMaterial2D playerRough;

    [Header("Achievement Info")]
    public int achievedBonusStar = 0;


    [Header("Corpse Setting")]
    [SerializeField] GameObject CorpsePrefab;
    bool SmoothUpdateRequired = false;


    [Header("Game Events Name")]
    public const string _playerDeadEventName = "PlayerDead";
    public static GameSceneManager instance;

    private void Awake()
    {
        instance = this;
        int number = GameSceneManager.instance.GroundLayer.value;
        while (number > 1)
        {
            number /= 2;
            GroundLayerIndex++;
        }

        number = GameSceneManager.instance.ObstacleLayer.value;
        while (number > 1)
        {
            number /= 2;
            ObstacleLayerIndex++;
        }

        number = GameSceneManager.instance.CorpseLayer.value;
        while (number > 1)
        {
            number /= 2;
            CorpseLayerIndex++;
        }

        number = GameSceneManager.instance.PlayerLayer.value;
        while (number > 1)
        {
            number /= 2;
            PlayerLayerIndex++;
        }
    }

    void Start()
    {
        SaveSystem.Save(SceneManager.GetActiveScene().name, stageInfo.PlayerStartPos.gameObject);
        ExecuteEvents();
        PlayerGroundList.Add(GameObject.FindGameObjectWithTag("Player"));

        GameEventsManager.StartListening(_playerDeadEventName, SpawnCorpse);
    }
    private void Update()
    {
        if (!GameStarted) return;
        if (GamePaused) return;
        PlayerMovementScript.instance.enabled = !PausedAction;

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
    public void SetCorpseList(GameObject Corpse)
    {

        if (!CorpseList.Contains(Corpse))
        {
            CorpseList.Add(Corpse);
        }
        if (CorpseList.Count <= stageInfo.CorpseLimit) return;
        RemoveCorpseFromList(CorpseList[0]);
    }

    public void RemoveCorpseFromList(GameObject obj)
    {
        CorpseList.Remove(obj);
        Destroy(obj);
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
 
    private void SpawnCorpse(object o)
    {
        StartCoroutine(PlayDeadandRespawnAnimation(o));
    }

    IEnumerator PlayDeadandRespawnAnimation(object o)
    {
        PausedAction = true;
        //Set animator to dead to play dead animation
        yield return new WaitUntil(() => GetAnimationDone());

        GameObject corpse = Instantiate(CorpsePrefab);
        corpse.GetComponent<Corpse>()._instantLock = (bool)o;
        corpse.transform.position = PlayerMovementScript.instance.transform.position;
        yield return new WaitForEndOfFrame();
        SetCorpseList(corpse);
        PreviewRespawnAnimation();

        yield return PreviewDone();
        if (corpse == null) yield break;
        corpse.SetActive(true);

        PausedAction = false;

        bool GetAnimationDone(/*Animator animator*/)
        {
            //check animation if done
            return true; //for now
        }
        void PreviewRespawnAnimation()
        {
            PlayerMovementScript.instance.GetComponentInChildren<SpriteRenderer>().enabled = false;
            PlayerMovementScript.instance.GetComponentInChildren<Rigidbody2D>().simulated = false;
            PlayerMovementScript.instance.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            PlayerMovementScript.instance.transform.position = SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition;
        }
        IEnumerator PreviewDone()
        {
            GameObject portal = Instantiate(Resources.Load<GameObject>("New/Prefabs/Animations/RespawnPortal"), PlayerMovementScript.instance.transform);
            portal.transform.SetParent(null);
            Animator animator = portal.GetComponentInChildren<Animator>();

            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.95f);
            PlayerMovementScript.instance.GetComponentInChildren<SpriteRenderer>().enabled = true;
            PlayerMovementScript.instance.GetComponentInChildren<Rigidbody2D>().simulated = true;
            yield return new WaitForSeconds(0.5f);
            animator.SetTrigger("Stop");
            yield return new WaitForSeconds(0.5f);
            Destroy(portal);
        }
    

    }

    public void RefreshSceneSetting()
    {
        ExecuteEvents();
    }
}
