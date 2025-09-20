using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class Corpse : MonoBehaviour
{
    public string CorpseName;
    void OnEnable()
    {
        CorpseName = gameObject.name;
        if (GameSceneManager.instance.stageInfo.CorpseMovable) MovableEvent();
        else
        {
            GetComponent<Collider2D>().excludeLayers = GameSceneManager.instance.ObstacleLayer;
            GetComponent<Rigidbody2D>().AddTorque(1, ForceMode2D.Impulse);
            Invoke("FreezeRigidBody", 1.5f);
        }
        if (GameSceneManager.instance.stageInfo.CorpseInteractable) InteractableEvent();
        if (GameSceneManager.instance.stageInfo.enableCorpseTimeLimit) StartCoroutine(TimeLimitEvent(GameSceneManager.instance.stageInfo.CorpseTimeLimit));
    }

    void FreezeRigidBody()
    {
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionX;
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
}
