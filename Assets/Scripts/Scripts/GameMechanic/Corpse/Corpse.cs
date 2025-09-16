using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class Corpse : MonoBehaviour
{
    public string CorpseName;
    public bool _lockDecided = false;
    public float _timeOutLength = 3.0f;
    void OnEnable()
    {
        CorpseName = gameObject.name;
        if (GameSceneManager.instance.stageInfo.CorpseMovable) MovableEvent();
        else
        {
            StartCoroutine(SetFixedPoint());
        }
        if (GameSceneManager.instance.stageInfo.CorpseInteractable) InteractableEvent();
        if (GameSceneManager.instance.stageInfo.enableCorpseTimeLimit) StartCoroutine(TimeLimitEvent(GameSceneManager.instance.stageInfo.CorpseTimeLimit));
    }

    void OnDestroy()
    {
        //Play Animation??
        if (GameSceneManager.instance.CorpseList.Contains(gameObject)) GameSceneManager.instance.CorpseList.Remove(this.gameObject);
    }

    void MovableEvent()
    {
        if (gameObject.TryGetComponent<TargetJoint2D>(out TargetJoint2D component))
        {
            component.enabled = false;
        }

        if (gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.constraints = RigidbodyConstraints2D.None;
        }
    }

    void InteractableEvent()
    {
        gameObject.AddComponent<InteractableComponent>();
    }

    IEnumerator TimeLimitEvent(float timeLimit)
    {
        float currentTime = 0.0f;
        while (currentTime < timeLimit)
        {
            currentTime += Time.deltaTime;
            yield return null;
        }

        Destroy(this.gameObject);
    }

    IEnumerator SetFixedPoint()
    {
        float _timeOut = 0.0f;
        while (!_lockDecided)
        {
            _timeOut += Time.deltaTime;
            yield return null;

            if (_timeOut >= _timeOutLength)
            {
                _lockDecided = true;
            }
        }
        yield return new WaitUntil(() => _lockDecided);
        if (gameObject.TryGetComponent<TargetJoint2D>(out TargetJoint2D component))
        {
            Debug.Log("hihi");
            component.enabled = true;
        }
    }
}
