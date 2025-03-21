using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class SeeSawSpike : MechanicsStatic
{
    //this is to detect which gameobject is collide with the spike
    private GameObject Object;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        //when player hit
        if(collision.gameObject.layer == 6)
        {
            Object = collision.gameObject;
            Object = DieAndCreateGrabbableObject(Object, true);
        }

        if(Object != null)
        //when corpse hit
        StartCoroutine(CorpseWaiting(GeneralWaitTime));
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Object = null;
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
