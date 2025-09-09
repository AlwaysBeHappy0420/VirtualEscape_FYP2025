using UnityEngine;

public class Corpse : MonoBehaviour
{
    void OnEnable()
    {
        if (GameSceneManager.instance.stageInfo.CorpseMovable) MovableEvent();
        if (GameSceneManager.instance.stageInfo.CorpseInteractable) InteractableEvent();
    }

    void MovableEvent()
    {
        if (gameObject.TryGetComponent<FixedJoint2D>(out FixedJoint2D component))
        {
            component.enabled = false;
        }
    }

    void InteractableEvent()
    {
        gameObject.AddComponent<InteractableComponent>();
    }
}
