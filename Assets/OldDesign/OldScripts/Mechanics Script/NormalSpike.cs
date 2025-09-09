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
    private GameObject Corpse;

    [SerializeField] private bool NeededToStick = false;

    private void Start()
    {

        Object = GameObject.FindGameObjectWithTag("Player");
    }

    //this is to detect whether player is on collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //detect using layer
        if (collision.gameObject.layer == ObjectLayerIndex)
        {
            Wait();
        }


    }

    private void Wait()
    {
        Corpse = DieAndCreateGrabbableObject(Object);
        AlignCorpseWithSpike();
        //to stick the corpse with the spike
        if (NeededToStick)
        {
            Corpse.GetComponent<FixedJoint2D>().enabled = true;
            Corpse.GetComponent<FixedJoint2D>().connectedBody = transform.gameObject.GetComponent<Rigidbody2D>();
        }

    }

    private void AlignCorpseWithSpike()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();

        if (col != null)
        {
            if (col.size.x > col.size.y)
            {
                // Horizontal spike, rotate corpse
                Corpse.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
            else
            {
                // Vertical spike, upright corpse
                Corpse.transform.rotation = Quaternion.identity;
            }
        }
    }
}
