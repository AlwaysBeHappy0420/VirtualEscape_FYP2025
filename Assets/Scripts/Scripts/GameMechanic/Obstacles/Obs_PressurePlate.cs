using NaughtyAttributes;
using UnityEngine;

public class Obs_PressurePlate : Obstacles
{
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = true;
                TriggerInGameEvent();
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = true;
                TriggerInGameEvent();
                break;
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = true;
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = true;
                break;
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = false;
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = false;
                break;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
