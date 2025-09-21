using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class IGE_CircleBigBoss : InGameEvents
{
    [HideInInspector] public bool enableSpawning = false;
    [SerializeField, ShowIf("enableSpawning")] GameObject _objectPrefab;
    [SerializeField, ShowIf("enableSpawning")] bool enableMultipleObjects = false;
    [SerializeField, ShowIf("enableSpawning")] float _gapToSpawn = 5.0f;
    [SerializeField, ShowIf("enableSpawning")] float _timeOutLimit = 10.0f;
    private GameObject _currentObject;
    private float _currentObjY;

    void OnValidate()
    {
        if (func == FunctionSelected.SpawnObject)
        {
            _currentEventName = SpawnObjectEventName;
            enableSpawning = true;
        }
        else
        {
            _currentEventName = null;
            enableSpawning = false;
        }
    }

    void Start()
    {
        GameEventsManager.StartListening(_currentEventName, SpawnObject);
        _currentObject = Instantiate(_objectPrefab, transform);
        StartCoroutine(SpawnObjectChecker());
    }

    void SpawnObject(object o)
    {
        _currentObject = Instantiate(_objectPrefab, transform);
    }

    IEnumerator SpawnObjectChecker()
    {
        float _timeOut = 0.0f;
        while (_triggered)
        {
            if (!enableMultipleObjects)
            {
                if (_currentObject != null)
                {
                    _timeOut += Time.deltaTime;
                    _currentObjY = _currentObject.transform.position.y;
                    if (_currentObjY <= -20 || _timeOut >= _timeOutLimit)
                    {
                        Destroy(_currentObject);
                        _timeOut = 0.0f;
                    }
                }

                if (_currentObject == null)
                {
                    yield return Wait(_gapToSpawn);
                    GameEventsManager.TriggerEvent(_currentEventName);
                }
            }
            else
            {
                _timeOut += Time.deltaTime;
                if (_timeOut >= _gapToSpawn)
                {
                    GameEventsManager.TriggerEvent(_currentEventName);
                    _timeOut = 0.0f;
                }
            }
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator Wait(float _waitTime)
    {
        yield return new WaitForSeconds(_waitTime);
    }

    public float GetTimeOutLimit()
    {
        return _timeOutLimit;
    }
}
