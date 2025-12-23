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

    public int DeadCount = 0;

    [Header("Game Info")]
    public bool GameStarted = false;
    public bool GamePaused = false;
    public bool GameInstantStop = false;
    public bool PausedAction = false;

    [Header("Camera Data")]
    public List<GameObject> PlayerGroundList = new();
    public List<GameObject> CorpseList = new();

    [Header("Layer Settings")]
    public LayerMask GroundLayer;
    public LayerMask ObstacleLayer;
    public LayerMask CorpseLayer;
    public LayerMask PlayerLayer;
    public LayerMask SpikeLayer;
    public LayerMask MixedLayer;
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


    [Header("Game Events Name")]
    public const string _playerDeadEventName = "PlayerDead";
    public static GameSceneManager instance;

    private AudioSource BGM;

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
        if(GetComponent<AudioSource>() == null)
        {
            BGM = gameObject.AddComponent<AudioSource>();
            GameSaveData.instance.BGMList.Add(BGM);
            BGM.playOnAwake = false;
            BGM.loop = true;
            BGM.clip = Resources.Load<AudioClip>("New/SoundEffects/Finished_GameActualBGM");
            BGM.Play();
            GameSaveData.instance.RefreshBGMSourceVolume();
        }
        SaveSystem.Save(SceneManager.GetActiveScene().name, stageInfo.PlayerStartPos.gameObject);
        ExecuteEvents();
        PlayerGroundList.Add(GameObject.FindGameObjectWithTag("Player"));

        GameEventsManager.StartListening(_playerDeadEventName, SpawnCorpse);
        string levelname = SceneManager.GetActiveScene().name;
        switch(levelname)
        {
            case string n when levelname == "Tutorial":
            if(GameSaveData.GameProgression<= 0)GameSaveData.GameProgression = 0;
            break;
            
            case string n when levelname == "Level1Stage1":
            if(GameSaveData.GameProgression<= 1)GameSaveData.GameProgression = 1;
            break;

            case string n when levelname == "Level1Stage2":
            if(GameSaveData.GameProgression<= 2)GameSaveData.GameProgression = 2;
            break;

            case string n when levelname == "Level1Stage3":
            if(GameSaveData.GameProgression<= 3)GameSaveData.GameProgression = 3;
            break;

            case string n when levelname == "Level2Stage1":
            if(GameSaveData.GameProgression<= 4)GameSaveData.GameProgression = 4;
            break;

            case string n when levelname == "Level2Stage2":
            if(GameSaveData.GameProgression<= 5)GameSaveData.GameProgression = 5;
            break;

            case string n when levelname == "Level2Stage3":
            if(GameSaveData.GameProgression<= 6)GameSaveData.GameProgression = 6;
            break;

            case string n when levelname == "Level3Stage1":
            if(GameSaveData.GameProgression<= 7)GameSaveData.GameProgression = 7;
            break;

            case string n when levelname == "Level3Stage2":
            if(GameSaveData.GameProgression<= 8)GameSaveData.GameProgression = 8;
            break;
        }
    }
    private void Update()
    {
        if (!GameStarted) 
        {
            Destroy(GameObject.FindGameObjectWithTag("BigBoss"));
            return;
        }
        if (GamePaused) return;
        PlayerMovementScript.instance.enabled = !PausedAction;

        return;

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
        GameObject corpse = Instantiate(CorpsePrefab);
        corpse.GetComponent<Corpse>()._instantLock = PlayerMovementScript.instance.Lock;
        corpse.SetActive(true);
        corpse.transform.position = PlayerMovementScript.instance.transform.position;
        yield return new WaitForEndOfFrame();
        SetCorpseList(corpse);
        PreviewRespawnAnimation();
        yield return new WaitForSeconds(0.1f);
        PreviewDone();


        PausedAction = false;


        void PreviewRespawnAnimation()
        {
            PlayerMovementScript.instance.GetComponentInChildren<SpriteRenderer>().enabled = false;
            PlayerMovementScript.instance.GetComponentInChildren<Rigidbody2D>().simulated = false;
            PlayerMovementScript.instance.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            PlayerMovementScript.instance.transform.position = SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition;
        }
        void PreviewDone()
        {
            // GameObject portal = Instantiate(Resources.Load<GameObject>("New/Prefabs/Animations/RespawnPortal"), PlayerMovementScript.instance.transform);
            // portal.transform.SetParent(null);
            // Animator animator = portal.GetComponentInChildren<Animator>();

            // yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.95f);
            PlayerMovementScript.instance.GetComponentInChildren<SpriteRenderer>().enabled = true;
            PlayerMovementScript.instance.GetComponentInChildren<Rigidbody2D>().simulated = true;
            // animator.SetTrigger("Stop");
            DeadCount ++;
            // Destroy(portal);
        }
    }

    public void RefreshSceneSetting()
    {
        ExecuteEvents();
    }
}
