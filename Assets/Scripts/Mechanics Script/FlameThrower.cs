using System;
using System.Collections;
using UnityEngine;

public class FlameThrower : MechanicsStatic
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate = null;
    private Pressureplate PressureScript = null;

    private int LayerIndex = 6; //6 is player
    private int SecondLayerIndex = 7; //7 is Corspe

    //this is to decide how long to disable player script when die;
    private float WaitTime = 0.0f;

    ////this is to know what has collide with the flame
    private GameObject Object;

    [SerializeField] private Animator animator;


    //this is a variable that should be decided by the developer if this flame thrower is needed to be switch
    [SerializeField] private bool IsReversed = false;

    private void Start()
    {
        if (PressurePlate == null)
            return;
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
    }

    private void Update()
    {
        //to see if PressureScript is null
        if (PressureScript == null)
            return;

        if (!PressureScript.Activated)
        {
            if (!IsReversed)
                AnimationTime("IsOpened", true);
            else
                AnimationTime("IsOpened", false);
        }
        else
        {
            if (!IsReversed)
                AnimationTime("IsOpened", false);
            else
                AnimationTime("IsOpened", true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Object = collision.gameObject;
        if (Object.layer == LayerIndex)
        {
            StartCoroutine(PlayerWaiting(WaitTime));
        }

        if (Object.layer == SecondLayerIndex)
        {
            StartCoroutine(CorpseWaiting(WaitTime));
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerIndex)
            Object = null;
        if (collision.gameObject.layer == SecondLayerIndex)
            Object = null;

    }

    IEnumerator PlayerWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        Die(Object);
        yield break;
    }

    IEnumerator CorpseWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        SceneStatus.DecreaseCorspeCount();
        Destroy(Object);
        yield break;
    }

    private void AnimationTime(string AnimationName,bool True_False)
    {
        animator.SetBool(AnimationName, True_False);
    }
}
