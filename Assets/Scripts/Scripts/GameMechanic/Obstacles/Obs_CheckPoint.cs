using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        switch (other.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                SaveSystem.Save(SceneManager.GetActiveScene().name, gameObject);
                TriggerInGameEvent();
                Activated = true;
                break;
        }
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
