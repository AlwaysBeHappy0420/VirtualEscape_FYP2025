using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Obs_Spike : Obstacles
{
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        if (PlayerMovementScript.instance.GetIfPlayerTouchingLayer(PlayerMovementScript.instance.ObstacleLayer))
        {
            if (other.collider.gameObject.name != PlayerMovementScript.instance.PlayerName) return;
            PlayerMovementScript.instance.SetPlayerStatus(true);
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
    }
}
