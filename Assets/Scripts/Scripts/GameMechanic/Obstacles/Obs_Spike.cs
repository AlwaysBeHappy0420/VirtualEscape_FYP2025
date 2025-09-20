using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Obs_Spike : Obstacles
{
    public bool _lockCorpse = false;
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                Activated = true;
                PlayerMovementScript.instance.SetPlayerStatus(true,_lockCorpse);
                break;
            case int layerindex when layerindex == GameSceneManager.instance.CorpseLayerIndex:
                Activated = true;
                break;
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.CorpseLayerIndex:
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
