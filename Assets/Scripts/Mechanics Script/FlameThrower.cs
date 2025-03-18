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

    [SerializeField] private bool IsAlwaysOpening = false;
    private float Timer = 0.0f;
    private bool closing = false;
    private void Start()
    {
        if (PressurePlate == null)
            return;
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
    }

    private void Update()
    {
        if(IsAlwaysOpening)
        {
            Timer += Time.deltaTime;

            if(!closing && Timer >= 3.0f)
            {
                animator.SetBool("IsOpened", false);
                gameObject.GetComponent<BoxCollider2D>().enabled = false;
                Timer = 0.0f;
                closing = true;
            }

            if(closing && Timer >=2.0f)
            {
                animator.SetBool("IsOpened", true);
                gameObject.GetComponent<BoxCollider2D>().enabled = true;
                Timer = 0.0f;
                closing = false;
            }
        }

        //to see if PressureScript is null
        if (PressureScript == null)
            return;

        if (!PressureScript.Activated)
        {
            if (!IsReversed)
            {
                AnimationTime("IsOpened", true);
                gameObject.GetComponent<BoxCollider2D>().enabled = true;
            }
            else
            {
                AnimationTime("IsOpened", false);
                gameObject.GetComponent<BoxCollider2D>().enabled = false;
            }
        }
        else
        {
            if (!IsReversed)
            {
                AnimationTime("IsOpened", false);
                gameObject.GetComponent<BoxCollider2D>().enabled = false;
            }
            else
            {
                AnimationTime("IsOpened", true);
                gameObject.GetComponent<BoxCollider2D>().enabled = true;
            }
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

    private void OnTriggerStay2D(Collider2D collision)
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
