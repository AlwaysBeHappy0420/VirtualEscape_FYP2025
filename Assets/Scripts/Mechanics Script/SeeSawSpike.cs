using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class SeeSawSpike : MechanicsStatic
{
    //this is to detect which gameobject is collide with the spike
    private GameObject Object;

    private int LayerIndex = 6; //6 is player
    private int SecondLayerIndex = 7; //7 is corpse

    private float Waittime = 0.0f; //wait time to give reaction time for animation


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Object = collision.gameObject;
        //when player hit
        if(Object.layer == LayerIndex)
        {
            StartCoroutine(PlayerWaiting(Waittime));
        }

        //when corpse hit
        if(Object.layer == SecondLayerIndex)
        {
            StartCoroutine(CorpseWaiting(Waittime));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Object = null;
    }

    IEnumerator PlayerWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        CreateGrabbableObject(Object, 0, 0.5f, true,true);
        Die(Object,true);

        //to stick the corpse with the spike
        Object.gameObject.GetComponent<FixedJoint2D>().enabled = true;
        Object.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();

        //letting the spike to become heavier to fall down
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
        yield break;
    }

    IEnumerator CorpseWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        //to stick the corpse with the spike
        Object.gameObject.GetComponent<FixedJoint2D>().enabled = true;
        Object.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();

        //letting the spike to become heavier to fall down
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
        yield break;
    }
}
