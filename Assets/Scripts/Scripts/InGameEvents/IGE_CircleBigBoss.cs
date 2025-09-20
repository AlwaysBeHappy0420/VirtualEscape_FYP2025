using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IGE_CircleBigBoss : InGameEvents
{
    [SerializeField] GameObject CircleBigBossPrefab;
    [SerializeField] float _gapToSpawnBoss = 5.0f;
    [SerializeField] float _timeOutLimit = 10.0f;
    private GameObject _currentBigBoss;
    private float _currentBigBoss_PosY;



    void Start()
    {
        if (func == FunctionSelected.SpawnCircleBoss)
        {
            _currentEventName = SpawnCircleBossEventName;
            GameEventsManager.StartListening(_currentEventName, SpawnBoss);
            _currentBigBoss = Instantiate(CircleBigBossPrefab, transform);
            StartCoroutine(SpawnNewBossChecker());
        }
    }

    void SpawnBoss(object o)
    {
        _currentBigBoss = Instantiate(CircleBigBossPrefab, transform);
    }

    IEnumerator SpawnNewBossChecker()
    {
        float _timeOut = 0.0f;
        while (_triggered)
        {
            if (_currentBigBoss != null)
            {
                _timeOut += Time.deltaTime;
                _currentBigBoss_PosY = _currentBigBoss.transform.position.y;
                if (_currentBigBoss_PosY <= -20 || _timeOut >= _timeOutLimit)
                {
                    Destroy(_currentBigBoss);
                    _timeOut = 0.0f;
                }
            }

            if (_currentBigBoss == null)
            {
                yield return Wait(_gapToSpawnBoss);
                GameEventsManager.TriggerEvent(_currentEventName);
            }
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator Wait(float _waitTime)
    {
        yield return new WaitForSeconds(_waitTime);
    }

}
