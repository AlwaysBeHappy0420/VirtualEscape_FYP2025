using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] ParticleSystem Burst;
    [SerializeField] ParticleSystem Collect;
    [SerializeField] Animator animator;
    private int LayerIndex = 6; //Player Layer Index

    private bool IsOn = false;
    //whenever player pass through the 

    private void Update()
    {
        if (PlayerStatus.PlayerLastPosition == transform.position)
        {
            IsOn = true;
        }
        else
        {
            IsOn = false;
            animator.SetBool("IsOn",false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerIndex)
        {
            return;
        
        }
        if(!IsOn)
            StartCoroutine(ParticleEffects());

        PlayerStatus.SetPosition(transform.position);
        Debug.Log("Save Point Changed");
    }

    IEnumerator ParticleEffects()
    {
        Collect.Play();
        Reask:
        if(!Collect.isPlaying)
        {
            Burst.Play();
            animator.SetBool("IsOn", true);
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
            goto Reask;
        }
        yield break;
    }
}
