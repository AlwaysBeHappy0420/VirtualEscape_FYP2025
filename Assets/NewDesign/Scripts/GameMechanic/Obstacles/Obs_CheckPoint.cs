using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class Obs_CheckPoint : Obstacles
{
    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (PlayerMovementScript.instance.GetIfPlayerTouchingLayer(PlayerMovementScript.instance.ObstacleLayer))
        {
            if (other.gameObject.name != PlayerMovementScript.instance.PlayerName) return;
            SaveSystem.Save(SceneManager.GetActiveScene().name, gameObject);
        }
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
    }
}
