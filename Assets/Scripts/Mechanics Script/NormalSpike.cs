using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NormalSpike : MechanicsStatic
{
    //this layer is to define which layer will be affected by the spike
    [SerializeField] private int LayerIndex =6;

    //this is to know what has collide with the spike, mostly player
    private GameObject Player;

    //this is to decide how long to disable player script when die;
    public float WaitTime = 0.0f;
    

    //this is to detect whether player is on collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //detect using layer
        if(collision.gameObject.layer == LayerIndex)
        {
            Player = collision.gameObject;
            StartCoroutine(Wait(WaitTime));
        }
    }

    IEnumerator Wait(float WaitTime)
    {
        yield return new WaitForSeconds(WaitTime);
        Die();
    }

    private void Die()
    {
        //dying animation
        Player.GetComponent<Rigidbody2D>().freezeRotation = false;
        Player.GetComponent<PlayerControl>().enabled = false;
        Player.GetComponentInChildren<AudioListener>().enabled = false;
        Player.GetComponentInChildren<UniversalAdditionalCameraData>().enabled = false;
        Player.gameObject.tag = "Corspe";
        Player.gameObject.layer = 7;
        Player.gameObject.name = "Corspe";
        if (SceneStatus.CorspeCountCheck())
        {
            Instantiate(PlayerPrefab, PlayerStatus.PlayerLastPosition, Quaternion.identity);
            SceneStatus.IncreaseCorspeCount();
        }
    }
}
