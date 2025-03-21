using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NormalSpike : MechanicsStatic
{
    //this layer is to define which layer will be affected by the spike
    [SerializeField] private int ObjectLayerIndex = 6;

    //this is to know what has collide with the spike, mostly player
    private GameObject Object;

    [SerializeField] private bool NeededToStick = false;
    

    //this is to detect whether player is on collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Object = collision.gameObject;
        //detect using layer
        if (collision.gameObject.layer == ObjectLayerIndex)
        {
            StartCoroutine(Wait(GeneralWaitTime));
        }
    }

    private void OnCollisionExit2D(UnityEngine.Collision2D collision)
    {
            Object = null;
    }


    IEnumerator Wait(float WaitTime)
    {
        yield return new WaitForSeconds(WaitTime);
        Object = DieAndCreateGrabbableObject(Object);

        //to stick the corpse with the spike
        if (NeededToStick)
        {
            Object.GetComponent<FixedJoint2D>().enabled = true;
            Object.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
        }

        yield break;
    }
}
