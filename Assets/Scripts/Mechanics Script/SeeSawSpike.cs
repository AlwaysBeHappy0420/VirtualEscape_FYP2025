using System.Collections;
using UnityEngine;

public class SeeSawSpike : MechanicsStatic
{
    private GameObject Object;

    private int LayerIndex = 6;
    private int SecondLayerIndex = 7;

    private float Waittime = 0.0f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Object = collision.gameObject;
        if(Object.layer == LayerIndex)
        {
            StartCoroutine(PlayerWaiting(Waittime));
        }

        if(Object.layer == SecondLayerIndex)
        {
            StartCoroutine(CorpseWaiting(Waittime));
        }
    }

    IEnumerator PlayerWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        Die(Object);
    }

    IEnumerator CorpseWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        Object.transform.SetParent(transform);
        //transform.gameObject.GetComponent<Rigidbody2D>().mass = 1.0f;
    }
}
