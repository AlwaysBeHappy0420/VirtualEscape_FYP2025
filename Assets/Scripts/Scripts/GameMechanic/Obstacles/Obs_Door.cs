using NaughtyAttributes;
using UnityEngine;

public class Obs_Door : Obstacles
{
    [SerializeField] bool enableConnection = false;
    [SerializeField] bool newLayersNeeded = false;
    [SerializeField, ShowIf("newLayersNeeded")] LayerMask _newActivatedLayers;
    [SerializeField, ShowIf("newLayersNeeded")] LayerMask _newPassableLayers;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;

    protected override void Start()
    {
    }
    void Update()
    {
        if (!enableConnection) return;
        if (!newLayersNeeded)
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = GameSceneManager.instance.PlayerLayer;
                //play open animation with collider attached
            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = 0;
            }
        }
        else
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = _newActivatedLayers;
                //play open animation with collider attached
            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = _newPassableLayers;
            }
        }
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
