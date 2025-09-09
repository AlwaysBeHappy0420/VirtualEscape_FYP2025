using System.Collections;
using UnityEngine;

public class BuzzSaw : MechanicsStatic
{
    private int LayerIndex = 6; //6 is player

    //this is to know what has collide with the spike, mostly player
    private GameObject Player;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == LayerIndex)
        {
            Player = collision.gameObject;
            StartCoroutine(Wait(GeneralWaitTime));
        }
    }

    IEnumerator Wait(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        DieAndCreateGrabbableObject(Player);
    }
}
