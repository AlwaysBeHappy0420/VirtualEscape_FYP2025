using System;
using System.Collections;
using UnityEngine;

public class FlameThrower : MechanicsStatic
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    private int LayerIndex = 6; //6 is player
    private int SecondLayerIndex = 7; //7 is Corspe

    //this is to decide how long to disable player script when die;
    private float WaitTime = 0.0f;

    ////this is to know what has collide with the flame
    private GameObject Object;

    [Header("Flame Size")]
    [Tooltip("Change this to adjust flame height")]
    public float FlameHeight = 1.0f;
    [Tooltip("Change this to adjust flame width")]
    public float FlameWidth = 1.0f;

    [SerializeField] private Animator animator;

    private void Start()
    {
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
        if (PressurePlate == null)
        {
            Debug.LogError("There must be a PressurePlate attached to this sript");
        }
    }

    private void Update()
    {
        //to see if PressureScript is null
        if (PressureScript == null)
            return;

        if (!PressureScript.Activated)
        {
            AnimationTime("IsOpened", true);
            transform.gameObject.GetComponent<BoxCollider2D>().size = new Vector2(FlameWidth, FlameHeight);
        }
        else
        {
            AnimationTime("IsOpened", false);
            transform.gameObject.GetComponent<BoxCollider2D>().size = new Vector2(0, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!PressureScript.Activated)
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
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!PressureScript.Activated)
        {
            if (collision.gameObject.layer == LayerIndex)
                Object = null;
            if (collision.gameObject.layer == SecondLayerIndex)
                Object = null;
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
        SceneStatus.DecreaseCorspeCount();
        Destroy(Object);
    }

    private void AnimationTime(string AnimationName,bool True_False)
    {
        animator.SetBool(AnimationName, True_False);
    }
}
