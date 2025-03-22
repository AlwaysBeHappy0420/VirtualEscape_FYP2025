using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
                FlameController("IsOpened", false);
                Timer = 0.0f;
                closing = true;
            }

            if(closing && Timer >=2.0f)
            {
                FlameController("IsOpened", true);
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
                FlameController("IsOpened", true);
            }
            else
            {
                FlameController("IsOpened", false);
            }
        }
        else
        {
            if (!IsReversed)
            {
                FlameController("IsOpened", false);
            }
            else
            {
                FlameController("IsOpened", true);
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
        DieAndCreateGrabbableObject(Object);
        yield break;
    }

    IEnumerator CorpseWaiting(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        if (SceneStatus.AdditionalCorpseCountInScene >= 1)
        {
            SceneStatus.DecreaseAdditionalCorspeCount();
        }
        else if (SceneStatus.PlayerOwnedCorpseCountInScene >= 1)
        {
            SceneStatus.DecreasePlayerOwnedCorspeCount();
        }
        Destroy(Object);
        yield break;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="AnimationName"> This is a string to hold the animator parameter, mostly using IsOpened for flame</param>
    /// <param name="True_False">This is a bool to decide wheter the fire is closing or not</param>
    private void FlameController(string AnimationName,bool True_False)
    {
        animator.SetBool(AnimationName, True_False);
        gameObject.GetComponent<BoxCollider2D>().enabled = True_False;
        StartCoroutine(EffectDelay(0.5f, True_False));
    }

    IEnumerator EffectDelay(float WaitTime, bool True_False)
    {
        yield return new WaitForSeconds(WaitTime);
        gameObject.GetComponentInChildren<Light2D>().enabled = True_False;
        gameObject.GetComponentInChildren<Volume>().enabled = True_False;
        yield break;
    }
}
