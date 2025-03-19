using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NormalSpike : MechanicsStatic
{
    //this layer is to define which layer will be affected by the spike
    [SerializeField] private int ObjectLayerIndex = 6;
    [SerializeField] private int SecondLayerIndex = 7;

    //this is to know what has collide with the spike, mostly player
    private GameObject Player;

    //this is to decide how long to disable player script when die;
    public float WaitTime = 0.0f;

    [SerializeField] private bool NeededToStick = false;
    

    //this is to detect whether player is on collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player = collision.gameObject;
        //detect using layer
        if (collision.gameObject.layer == ObjectLayerIndex)
        {
            
            StartCoroutine(Wait(WaitTime));
        }

        //when corpse hit
        if (Player.layer == SecondLayerIndex)
        {
            StartCoroutine(CorpseWaiting(WaitTime));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Player = null;
    }


    IEnumerator Wait(float WaitTime)
    {
        yield return new WaitForSeconds(WaitTime);
        CreateGrabbableObject(Player, 0f, 0f, true);
        Die(Player);

        //to stick the corpse with the spike
        if (NeededToStick)
        {
            Player.GetComponent<FixedJoint2D>().enabled = true;
            Player.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
        }

        //letting the spike to become heavier to fall down
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
        yield break;
    }

    IEnumerator CorpseWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        //to stick the corpse with the spike
        if (NeededToStick)
        {
            Player.GetComponent<FixedJoint2D>().enabled = true;
            Player.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
        }

        //letting the spike to become heavier to fall down
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
        yield break;
    }
}
