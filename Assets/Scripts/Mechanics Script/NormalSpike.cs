using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NormalSpike : MechanicsStatic
{
    //this layer is to define which layer will be affected by the spike
    [SerializeField] private int ObjectLayerIndex = 6;

    //this is to know what has collide with the spike, mostly player
    private GameObject Player;

    //this is to decide how long to disable player script when die;
    public float WaitTime = 0.0f;
    

    //this is to detect whether player is on collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //detect using layer
        if(collision.gameObject.layer == ObjectLayerIndex)
        {
            Player = collision.gameObject;
            StartCoroutine(Wait(WaitTime));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Player = null;
    }


    IEnumerator Wait(float WaitTime)
    {
        yield return new WaitForSeconds(WaitTime);
        CreateGrabbableObject(Player, 0, 0.5f, true,true);
        Die(Player);
    }
}
