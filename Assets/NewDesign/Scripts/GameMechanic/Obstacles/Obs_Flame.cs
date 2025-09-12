using NaughtyAttributes;
using UnityEngine;

public class Obs_Flame : Obstacles
{
    [SerializeField] bool enableConnection = false;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;
    protected override void OnCollisionEnter2D(Collision2D other)
    {

    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (enableConnection)
        {
            if (!obs_PressurePlate.Activated) return;
        }
            
        switch (other.gameObject.layer)
            {
                case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                    PlayerMovementScript.instance.SetPlayerStatus(true);
                    break;
                case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                    //play animation?
                    Destroy(other.gameObject);
                    break;
            }
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
