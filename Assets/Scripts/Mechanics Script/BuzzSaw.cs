using System.Collections;
using UnityEngine;

public class BuzzSaw : MechanicsStatic
{
    private int LayerIndex = 6; //6 is player

    //this is to know what has collide with the spike, mostly player
    private GameObject Player;

    //this is to decide how long to disable player script when die;
    private float WaitTime = 0.0f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == LayerIndex)
        {
            Player = collision.gameObject;
            StartCoroutine(Wait(WaitTime));
        }
    }

    IEnumerator Wait(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        CreateGrabbableObject(Player, 0, 0.5f, true,true);
        Die(Player);
    }
}
