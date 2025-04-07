using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class SeeSawSpike : MechanicsStatic
{
    //this is to detect which gameobject is collide with the spike
    private GameObject Object;
    private GameObject Corpse;


    private void Start()
    {
        Object = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        //when player hit
        if(collision.gameObject.layer == 6)
        {
            Corpse = DieAndCreateGrabbableObject(Object, true);
        }

        if(Corpse != null)
        //when corpse hit
        CorpseWaiting();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 0.8f;
    }

    private void CorpseWaiting()
    {

        //to stick the corpse with the spike
        Corpse.gameObject.GetComponent<FixedJoint2D>().enabled = true;
        Corpse.gameObject.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();

        //letting the spike to become heavier to fall down
        transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
    }
}
