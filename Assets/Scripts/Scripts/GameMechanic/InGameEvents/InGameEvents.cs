using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class InGameEvents : MonoBehaviour
{
    [HideInInspector] public string _currentEventName;
    public FunctionSelected func;
    public string newName = null;
    [HideInInspector] public bool _triggered = true;
    [HideInInspector] public bool enableToggleClosedGround = false;
    [HideInInspector] public bool enableToggleFlameController = false;
    [HideInInspector] public bool enableLightChanging = false;
    

    [Header("ToggleOnOff Closed Ground Setting")]
    [SerializeField, ShowIf("enableToggleClosedGround")] GameObject _closedGround;
    [SerializeField, ShowIf("enableToggleClosedGround")] bool DestroyIt = false;
    [SerializeField, ShowIf("enableToggleClosedGround")] bool DestroyThis = false;
    [SerializeField, ShowIf("enableToggleClosedGround")] ToggleStyle style = ToggleStyle.CollisionPurpose;
    private AnimatedTile AnimatedClosingTile;
    private AnimatedTile AnimatedOpeningTile;


    [Header("FlameController Settings")]
    [SerializeField, ShowIf("enableToggleFlameController")] GameObject OpenedObject;
    [SerializeField, ShowIf("enableToggleFlameController")] bool _activeStatus = false;
    [SerializeField, ShowIf("enableToggleFlameController")] bool _converyorAsWell = false;


    [Header("LightChanging Settings")]
    [SerializeField, ShowIf("enableLightChanging")] Volume volume;

    protected string ToggleClosedGroundEventName = "ToggleClosedGround";
    protected string SpawnObjectEventName = "SpawnCircleBoss";
    protected string FlameControllerEventName = "FlameController";
    protected string RemoveAllCorpsesEventName = "RemoveAllCorpse";
    protected string LightChangingEffectEventName = "LightChangingEffect";

    public enum FunctionSelected
    {
        ToggleOnOffStatus,
        SpawnObject,
        FlameController,
        RemoveAllCorpses,
        LightChangingEffect
    }

    public enum ToggleStyle
    {
        OnAndOff,
        CollisionPurpose
    }

    void OnValidate()
    {
        if (func == FunctionSelected.RemoveAllCorpses)
        {
            _currentEventName = RemoveAllCorpsesEventName;
            enableToggleClosedGround = false;
            enableToggleFlameController = false;
            enableLightChanging = false;
        }
        else if (func == FunctionSelected.FlameController)
        {
            _currentEventName = FlameControllerEventName;
            enableToggleClosedGround = false;
            enableToggleFlameController = true;
            enableLightChanging = false;
        }
        else if (func == FunctionSelected.ToggleOnOffStatus)
        {
            _currentEventName = ToggleClosedGroundEventName;
            enableToggleClosedGround = true;
            enableToggleFlameController = false;
            enableLightChanging = false;
        }
        else if(func == FunctionSelected.LightChangingEffect)
        {
            _currentEventName = LightChangingEffectEventName;
            enableLightChanging = true;
            enableToggleClosedGround = false;
            enableToggleFlameController = false;
        }
    }
    void Start()
    {
        AnimatedClosingTile = Resources.Load<AnimatedTile>("New/TileSprite/Ruletiles/ClosingAnimatedTiles");
        AnimatedOpeningTile = Resources.Load<AnimatedTile>("New/TileSprite/Ruletiles/OpeningAnimatedTile");
        if (newName != null)
        {
            if (func == FunctionSelected.RemoveAllCorpses) GameEventsManager.StartListening(newName, RemoveAllCorpses);
            else if (func == FunctionSelected.FlameController) GameEventsManager.StartListening(newName, ToggleFlameController);
            else if (func == FunctionSelected.ToggleOnOffStatus) GameEventsManager.StartListening(newName, ToggleClosedGroundOnOff);
            else if (func == FunctionSelected.LightChangingEffect) GameEventsManager.StartListening(newName, LightChangingEffect);
        }
        else
        {
            if (func == FunctionSelected.RemoveAllCorpses) GameEventsManager.StartListening(_currentEventName, RemoveAllCorpses);
            else if (func == FunctionSelected.FlameController) GameEventsManager.StartListening(_currentEventName, ToggleFlameController);
            else if (func == FunctionSelected.ToggleOnOffStatus) GameEventsManager.StartListening(_currentEventName, ToggleClosedGroundOnOff);
            else if (func == FunctionSelected.LightChangingEffect) GameEventsManager.StartListening(_currentEventName, LightChangingEffect);
        }
    }

    void OnDestroy()
    {
        if (func == FunctionSelected.RemoveAllCorpses) GameEventsManager.StopListening(_currentEventName, RemoveAllCorpses);
        else if (func == FunctionSelected.FlameController)  GameEventsManager.StopListening(_currentEventName, ToggleFlameController);
        else if (func == FunctionSelected.ToggleOnOffStatus)  GameEventsManager.StopListening(_currentEventName, ToggleClosedGroundOnOff);
    }

    private void RemoveAllCorpses(object o)
    {
        while (GameSceneManager.instance.CorpseList.Count > 0)
        {
            GameSceneManager.instance.RemoveCorpseFromList(GameSceneManager.instance.CorpseList[0]);
        }
        Destroy(this);
    }

    private void ToggleFlameController(object o)
    {
        Obs_Flame[] _flames = OpenedObject.GetComponentsInChildren<Obs_Flame>(true);
        foreach (var obj in _flames)
        {
            obj.gameObject.SetActive(_activeStatus);
        }
        if (_converyorAsWell)
        {
            Obs_Conveyor[] conveyors = OpenedObject.GetComponentsInChildren<Obs_Conveyor>(true);

            foreach (var obj in conveyors)
            {
                obj.ConveySpeed = 0.0f;
                obj.Working = false;
                obj.ActivateBelt(obj.Working);
                obj.enabled = false;
            }
        }
    }

    private void LightChangingEffect(object o)
    {
        StartCoroutine(SceneChangingEffect());
    }

    bool Filmgrain = false;

    IEnumerator SceneChangingEffect()
    {
        GameSceneManager.instance.GamePaused = true;
        if(!volume.profile.TryGet<ColorAdjustments>(out ColorAdjustments colorAdj)) yield break;
        if(!volume.profile.TryGet<Vignette>(out Vignette vignette)) yield break;
        if(!volume.profile.TryGet<FilmGrain>(out FilmGrain filmGra)) yield break;

        if(Filmgrain) filmGra.intensity.value = 1.0f;
        else filmGra.intensity.value = 0.0f;

        colorAdj.saturation.value = -100;
        float timer = 0.0f;
        bool changing = false;
        //blinking
        while(timer <= 2.0f)
        {
            timer += Time.deltaTime;

            if(timer % 0.25f <= 0.1f) changing = true;
            else changing = false;

            if(changing) colorAdj.saturation.value = -100;
            else colorAdj.saturation.value = 0;

            if(vignette.intensity.value <= 0.6f) vignette.intensity.value += Time.deltaTime * 0.5f;
            yield return null;
        }

        colorAdj.saturation.value = 0;
        colorAdj.postExposure.value = -10f;


        //black screen time
        timer = 0.0f;
        while (timer <= 1.0f)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        vignette.intensity.value = 1.0f;

        timer = 0.0f;
        while(timer <= 2.0f)
        {
            vignette.intensity.value -= Time.deltaTime * 0.5f;
            if(colorAdj.postExposure.value <=0.0f) colorAdj.postExposure.value += Time.deltaTime * 5;

            timer += Time.deltaTime;
            yield return null;
        }
        colorAdj.postExposure.value = 0.0f;
        vignette.intensity.value = 0.0f;

        if(Filmgrain) filmGra.intensity.value = 0f;
        else filmGra.intensity.value = 1.0f;

        Filmgrain = !Filmgrain;
        GameSceneManager.instance.GamePaused = false;
    }

    void ToggleClosedGroundOnOff(object o)
    {
        if (_closedGround == null) return;
        bool _closedGroundActiveStatus = false;

        if (DestroyIt)
        {
            if (!_triggered) return;

            if (_closedGround.TryGetComponent<IGE_CircleBigBoss>(out IGE_CircleBigBoss component))
            {
                Destroy(component._currentObject);
            }

            Destroy(_closedGround);
        }



        if (style == ToggleStyle.OnAndOff)
        {
            _closedGroundActiveStatus = _closedGround.activeInHierarchy;
            _closedGround.SetActive(!_closedGroundActiveStatus);
            if (DestroyThis)
            {
                Destroy(this);
            }
            return;
        }
        if (_closedGround.GetComponentInChildren<TilemapCollider2D>().enabled && style == ToggleStyle.CollisionPurpose) TriggerAnimatedClosingTileMap();
        else if(style == ToggleStyle.CollisionPurpose)TriggerAnimatedOpeningTileMap();
        
        if (DestroyThis)
        {
            Destroy(this);
        }

    }

    void TriggerAnimatedClosingTileMap()
    {
        Tilemap tilemap = _closedGround.GetComponentInChildren<Tilemap>();
        tilemap.SwapTile(AnimatedOpeningTile, AnimatedClosingTile);

        tilemap.gameObject.GetComponent<TilemapCollider2D>().enabled = false;
                tilemap.RefreshAllTiles();
    }

    void TriggerAnimatedOpeningTileMap()
    {
        Tilemap tilemap = _closedGround.GetComponentInChildren<Tilemap>();
        tilemap.SwapTile(AnimatedClosingTile, AnimatedOpeningTile);

        tilemap.gameObject.GetComponent<TilemapCollider2D>().enabled = true; ;
                tilemap.RefreshAllTiles();
    }
}
