using System.Collections;
using System.ComponentModel;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class Obstacles : MonoBehaviour
{
    [HideInInspector] public bool Activated = false;
    [HideInInspector] public bool Destroyable = false;
    protected abstract void OnCollisionEnter2D(Collision2D other);

    protected abstract void OnCollisionExit2D(Collision2D other);

    protected abstract void OnTriggerEnter2D(Collider2D other);

    protected abstract void OnTriggerExit2D(Collider2D other);

    protected virtual void Start()
    {
        if (GameSceneManager.instance.eventInfo.enableChangeGravityDirection)
        {
            gameObject.AddComponent<IGE_MovingEvent>();
        }
    }

    protected void TriggerInGameEvent()
    {
        if (!gameObject.TryGetComponent<InGameEvents>(out InGameEvents component)) return;
        GameEventsManager.TriggerEvent(component._currentEventName);
    }
    
}
