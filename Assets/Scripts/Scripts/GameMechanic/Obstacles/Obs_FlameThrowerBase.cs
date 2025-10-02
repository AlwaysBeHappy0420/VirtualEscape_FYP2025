using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Obs_FlameThrowerBase : MonoBehaviour
{
    [SerializeField] bool StartActive = true;
    [SerializeField] bool enableConnection = false;
    [SerializeField] bool enableAutomation = false;
    [SerializeField] Obs_Flame _flame;

    [Header("Automation Info")]
    [SerializeField, ShowIf("enableAutomation")] float _gapTime = 3.0f;
    [SerializeField, ShowIf("enableAutomation")] float _existTime = 3.0f;

    [Header("Connection Info")]
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;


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
                        _currentTime = 0.0f;
                    }
                }
                else
                {
                    _currentTime += Time.deltaTime;
                    if (_currentTime >= _gapTime)
                    {
                        _flame.gameObject.SetActive(true);
                        _currentTime = 0.0f;
                    }
                }
            }

            yield return new WaitForEndOfFrame();
        }
    }
}
