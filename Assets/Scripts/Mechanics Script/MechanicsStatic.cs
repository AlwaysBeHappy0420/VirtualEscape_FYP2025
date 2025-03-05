using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField]protected GameObject PlayerPrefab;
    public void Die(GameObject Object)
    {
        //dying animation
        Object.GetComponent<Rigidbody2D>().freezeRotation = false;
        Object.GetComponent<PlayerControl>().enabled = false;
        Object.GetComponentInChildren<AudioListener>().enabled = false;
        Object.GetComponentInChildren<UniversalAdditionalCameraData>().enabled = false;
        Object.gameObject.tag = "Corpse";
        Object.gameObject.layer = 7;
        Object.gameObject.name = "Corpse";
        if (SceneStatus.CorspeCountCheck())
        {
            Instantiate(PlayerPrefab, PlayerStatus.PlayerLastPosition, Quaternion.identity);
            SceneStatus.IncreaseCorspeCount();
        }
        
    }
}
