using NaughtyAttributes;
using UnityEngine;

public class Obs_Door : Obstacles
{
    [SerializeField] bool enableConnection = false;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;

    void Update()
    {
        if (!enableConnection) return;
        if (obs_PressurePlate.Activated)
        {
            //play open animation with collider attached
        }
        else
        {
            //play close animation with collider attached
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
