using System.Collections;
using UnityEngine;

public class AnimationState : MonoBehaviour
{
    //to always get player gameobject
    [SerializeField] private GameObject Player;
    //this is to hold player script
    private PlayerControl PlayerScript;

    //animator is independent from player (attaching this to sprite, only appearance will be changed)
    private Animator animator;

    [Header("==============ANIMATIONS=================")]
    public AnimatorOverrideController[] AnimationsArray; // this is an array to hold animations that is going to be replace
    //if new specific aniamtions is added, should be adding a who new animator override controller

    private int AscendingOrder = 0;
    private bool Changing = false;
    private float IdleTimer = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerScript = Player.GetComponent<PlayerControl>();
        animator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Player == null)
            Player = GameObject.FindGameObjectWithTag("Player");

        if (Player.gameObject.CompareTag("Corpse"))
        {
            Player = null;
            //Player is dead
            animator.SetBool("IsDead", true);
        }

        //Changing Animation State Start
        if (PlayerScript.IsJumping) 
            animator.SetBool("IsJumping", true);
        else 
            animator.SetBool("IsJumping", false);

        if (PlayerScript.IsRunning) 
            animator.SetBool("IsRunning", true);
        else 
            animator.SetBool("IsRunning", false);


        if (PlayerScript.IsFalling) 
            animator.SetBool("IsFalling", true);
        else 
            animator.SetBool("IsFalling", false);

        if(PlayerScript.IsIdle) 
            animator.SetBool("IsIdle", true);
        else 
            animator.SetBool("IsIdle", false);

        //Changing Animations State End

        //Idle Timer is added to avoid controller is changed when player is doing some continuous animation like jumping to falling, and it may conflicts from the appearance
        //player need to stand on the ground enough time to change the motion
        if (PlayerScript.IsGrounded())
            IdleTimer += Time.deltaTime;
        else
            IdleTimer = 0;


        //Setting a period to change the override controller, adding override controller to have different behaviours for player
        if (!Changing && IdleTimer >=5.0f)
        {
            Changing = true;
            //StartCoroutine(PlayAnimation());
            ChangingController();
        }

    }

    private void ChangingController()
    {
        // changing by ascending order of override controller array
        AscendingOrder++;
        if (AscendingOrder >= AnimationsArray.Length)
        {
            AscendingOrder = 0;
        }
        //change the runtime animator controller
        animator.runtimeAnimatorController = AnimationsArray[AscendingOrder];
        IdleTimer = 0;
        Changing = false;
    }

    //IEnumerator PlayAnimation()
    //{
    //    yield return new WaitForSeconds(AnimationWaitTime);
    //    // changing by ascending order of override controller array
    //    AscendingOrder++;
    //    if (AscendingOrder >= AnimationsArray.Length)
    //    {
    //        AscendingOrder = 0;
    //    }
    //    //change the runtime animator controller
    //    animator.runtimeAnimatorController = AnimationsArray[AscendingOrder];

    //    Changing = false;
    //    yield break;

    //}
}
