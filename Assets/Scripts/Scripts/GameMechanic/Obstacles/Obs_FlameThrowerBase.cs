using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Obs_FlameThrowerBase : MonoBehaviour
{
    public int flameLength = 1;

    [SerializeField] GameObject UpperBase;
    [SerializeField] GameObject LowerBase;
    [SerializeField] GameObject FlameHolder;
    [SerializeField] bool StartActive = true;
    [SerializeField] bool enableConnection = false;
    [SerializeField] bool enableAutomation = false;
    [SerializeField] Obs_Flame _flame;

    [SerializeField] Sprite ActivatedBaseSprite;
    [SerializeField] Sprite DisabledBaseSprite;
    [SerializeField] Sprite ActivatedUpperSprite;
    [SerializeField] Sprite DisabledUpperSprite;

    [Header("Automation Info")]
    [SerializeField, ShowIf("enableAutomation")] float _gapTime = 3.0f;
    [SerializeField, ShowIf("enableAutomation")] float _existTime = 3.0f;

    [Header("Connection Info")]
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;


    void OnValidate()
    {
        UpperBase.transform.localPosition = new Vector3(0, flameLength + 1, 0);
    }
    void Awake()
    {
        _flame = GetComponentInChildren<Obs_Flame>();
        if (_flame == null)
        {
            Debug.LogError("This flamethrower will not work without flame script attached");
        }
    }

    void Start()
    {
        for(int i = 1;i<=flameLength; i++)
        {
            GameObject flame = Instantiate(Resources.Load<GameObject>("New/Prefabs/Obstacles/Flame"), FlameHolder.transform);
            flame.transform.localPosition = new Vector3(0, i - 1, 0);
        }
        if (GameSceneManager.instance.eventInfo.enableChangeGravityDirection)
        {
            gameObject.AddComponent<IGE_MovingEvent>();
        }

        _flame.gameObject.SetActive(StartActive);
        if (enableAutomation)
        {
            StartCoroutine(FireAutomated());
        }
        else if (enableConnection)
        {
            StartCoroutine(FireConnected());
        }
    }

    public void SetFlameStatus(bool activeStatus)
    {
        _flame.gameObject.SetActive(activeStatus);
    }

    IEnumerator FireConnected()
    {
        while (enableConnection)
        {
            _flame.gameObject.SetActive(!obs_PressurePlate.Activated);
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator FireAutomated()
    {
        float _currentTime = 0.0f;
        while (enableAutomation)
        {
            if (enableConnection && obs_PressurePlate.Activated)
            {
                _flame.gameObject.SetActive(false);
                foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
                {
                    if (renderer.gameObject.name == "BaseSprite")
                    {
                        renderer.sprite = DisabledBaseSprite;
                    }
                    else
                    {
                        renderer.sprite = DisabledUpperSprite;
                    }
                }
                _currentTime = 0.0f;
            }
            else
            {
                if (_flame.gameObject.activeSelf)
                {
                    _currentTime += Time.deltaTime;

                    if (_currentTime >= _existTime)
                    {
                        _flame.gameObject.SetActive(false);
                        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
                        {
                            if (renderer.gameObject.name == "BaseSprite")
                            {
                                renderer.sprite = DisabledBaseSprite;
                            }
                            else
                            {
                                renderer.sprite = DisabledUpperSprite;
                            }
                        }
                        _currentTime = 0.0f;
                    }
                }
                else
                {
                    _currentTime += Time.deltaTime;
                    if (_currentTime >= _gapTime)
                    {
                        _flame.gameObject.SetActive(true);
                        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
                        {
                            if (renderer.gameObject.name == "BaseSprite")
                            {
                                renderer.sprite = ActivatedBaseSprite;
                            }
                            else
                            {
                                renderer.sprite = ActivatedUpperSprite;
                            }
                        }
                        _currentTime = 0.0f;
                    }
                }
            }

            yield return new WaitForEndOfFrame();
        }
    }
}
