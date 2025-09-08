using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    private const float Gravity = -9.8f;
    Rigidbody2D rb;
    CapsuleCollider2D Collider;
    public PlayerSO playerStatsReference;
    private KeyCode NormalJump = KeyCode.W;
    private KeyCode Jump = KeyCode.Space;

    [HideInInspector]
    public bool DoubleJumpEnabled = false;

    [Header("Info Inspector")]
    [SerializeField] float holdJumpTime = 0.0f;
    [SerializeField] float holdJumpScale = 1.0f;
    [SerializeField] int GroundLayerIndex = 0;
    [SerializeField] float fallingTimeFromPlatform = 0.0f;
    [SerializeField] float airtimeNoActionTime = 0;
    [SerializeField] bool InstantFall = false;
    [SerializeField] bool HoldingJump = false;
    [SerializeField] int jumpTimesCounts = 1;
    [SerializeField] float GravityScale = 7.5f;



    [Header("Layer Settings")]
    [SerializeField] LayerMask GroundLayer;

    [Header("Conditions")]
    [SerializeField] bool OnGround = false;
    [SerializeField] bool IsJumpingUp = false;
    [SerializeField] bool IsFalling = false;
    [SerializeField] bool JumpActionOnHold = false;
    [SerializeField] bool nonGroundCollision = false;
    [SerializeField] bool coyoteJump = false;



    public static PlayerMovementScript instance;
    private void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        Collider = GetComponent<CapsuleCollider2D>();
        Physics2D.gravity = new Vector2(0, Gravity);
        int number = GroundLayer.value;
        while (number > 1)
        {
            number /= 2;
            GroundLayerIndex++;
        }
    }

    private void Start()
    {
        jumpTimesCounts = playerStatsReference.jumpTimesCounts;
        GravityScale = playerStatsReference.GravityScale;

    }

    // Update is called once per frame
    void Update()
    {
        CheckCondition();
        PlayerInput();
    }

    private void FixedUpdate()
    {
        OptimizePerformance();
    }

    void PlayerInput()
    {

        rb.linearVelocityX = Input.GetAxisRaw("Horizontal") * playerStatsReference.moveSpeed;
        ResetGravity();
        InstantFallFunc();
        

        //below should hold only jump action
        if (!DoubleJumpEnabled)
        {
            if (!OnGround) return;
        }

        //if(GameSceneManager.instance.settingsSO.HoldJumpEnabled) HoldJumpFunc();
        //else
        NormalJumpFunc();

        //void HoldJumpFunc()
        //{
        //    if (Input.GetKeyDown(Jump))
        //    {
        //        HoldingJump = true;
        //        holdJumpTime = 0.0f;
        //        if (OnGround) holdJumpScale = playerStatsReference.holdJumpMinimumScale;
        //        else holdJumpScale = playerStatsReference.holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost;
        //    }

        //    if (HoldingJump)
        //    {
        //        holdJumpTime += Time.deltaTime;
        //        if (holdJumpScale <= playerStatsReference.holdJumpMaximumScale)
        //        {
        //            holdJumpScale = holdJumpTime * playerStatsReference.ScaleOverTime;
        //            if (holdJumpScale <= playerStatsReference.holdJumpMinimumScale)
        //            {
        //                holdJumpScale = playerStatsReference.holdJumpMinimumScale;
        //            }
        //        }
        //    }

        //    if(Input.GetKeyUp(Jump))
        //    {
        //        jumpAction();
        //        HoldingJump = false;
        //    }
        //}

        void NormalJumpFunc()
        {
            //if (Input.GetKey(NormalHold))
            //{
            //    holdJumpTime += Time.deltaTime;
            //    if (holdJumpScale <= playerStatsReference.holdJumpMaximumScale)
            //    {
            //        holdJumpScale = holdJumpTime * playerStatsReference.ScaleOverTime;
            //        if (holdJumpScale <= playerStatsReference.holdJumpMinimumScale)
            //        {
            //            holdJumpScale = playerStatsReference.holdJumpMinimumScale;
            //        }
            //    }
            //}
            //else
            //{
            //    holdJumpTime = 0.0f;
            //    if (OnGround) holdJumpScale = playerStatsReference.holdJumpMinimumScale;
            //    else holdJumpScale = playerStatsReference.holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost;
            //}
            if (Input.GetKeyDown(NormalJump))
            {
                jumpAction();
            }
        }

        void jumpAction()
        {
            if (jumpTimesCounts > 0)
            {
                jumpTimesCounts -= 1;
                rb.linearVelocityY = playerStatsReference.holdJumpMinimumScale * playerStatsReference.jumpForce;
            }

        }

        void InstantFallFunc()
        {
            if(Input.GetKey(KeyCode.S))
            {
                InstantFall = true;
            }
            if(Input.GetKeyUp(KeyCode.S))
            {
                InstantFall = false;
            }
        }

        void ResetGravity()
        {
            GravityScale = playerStatsReference.GravityScale;
            Physics2D.gravity = new Vector2(0, Gravity);
        }
    }

    void CheckCondition()
    {
        if (!Collider.IsTouchingLayers(GroundLayer))
        {
            OnGround = false;
            fallingTimeFromPlatform += Time.deltaTime;
        }

        if (rb.linearVelocityY < 0)
        {
            IsJumpingUp = false;
            IsFalling = true;
        }
        else if (rb.linearVelocityY > 0)
        {
            IsJumpingUp = true;
            IsFalling = false;
        }
        else
        {
            IsFalling = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.layer != GroundLayerIndex)
        {
            nonGroundCollision = true;
            return;
        }
        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 contactPoint = contact.point;
            if (contactPoint.y > transform.position.y - Collider.size.y / 2.5f)
            {
                nonGroundCollision = true;
                continue;
            }
            OnGround = true;
            nonGroundCollision = false;
            coyoteJump = false;
            IsJumpingUp = false;
            fallingTimeFromPlatform = 0;
            if (!DoubleJumpEnabled) jumpTimesCounts = 1;
            else jumpTimesCounts = 2;
        }
    }

    void OptimizePerformance()
    {
        if (IsFalling)
        {
            Physics2D.gravity = new Vector2(0, Gravity * CheckForGroundDistance());
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, playerStatsReference.detectDistance, GroundLayer);
            if (!hit)
            {
                if (!playerStatsReference.CoyoteTime_Enabled) return;
                if (!Input.GetKey(Jump)) return;

                if (fallingTimeFromPlatform <= playerStatsReference.coyoteTime && !IsJumpingUp)
                {
                    Coyote_JumpAction();
                }

                return;
            }
            if (Input.GetKey(Jump) && !JumpActionOnHold)
            {
                StartCoroutine(Hold_JumpAction());
            }
        }

        if (IsJumpingUp)
        {
            RaycastHit2D leftHit = Physics2D.Raycast(new Vector2(transform.position.x - Collider.size.x / 2, transform.position.y), Vector2.up, playerStatsReference.detectDistance, GroundLayer);
            RaycastHit2D rightHit = Physics2D.Raycast(new Vector2(transform.position.x + Collider.size.x / 2, transform.position.y), Vector2.up, playerStatsReference.detectDistance, GroundLayer);

            if (leftHit && rightHit) return;

            if (leftHit) rb.linearVelocityX += playerStatsReference.sidePushForce;
            if (rightHit) rb.linearVelocityX -= playerStatsReference.sidePushForce;
        }

        if (InstantFall)
        {
            rb.linearVelocityY -= playerStatsReference.InstantFallForce;
        }

    }

    float CheckForGroundDistance()
    {
        if (OnGround) return 1.0f;

        float maxDistance = 10.0f;
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - Collider.size.y / 2), Vector2.down, maxDistance, GroundLayer);

        if(hit.collider != null)
        {
            float estimatedDistance = 0.0f;

            if(hit.distance <=1)
            {
                estimatedDistance = 1.0f;
            }
            else
            {
                estimatedDistance = hit.distance;
            }
            return Mathf.Pow(estimatedDistance, playerStatsReference.gravityScaleBoost);
        }
        return 10.0f;
    }

    IEnumerator Hold_JumpAction()
    {
        JumpActionOnHold = true;
        float currentScale = holdJumpScale;
        float timeOut = 0.0f;
        while (IsFalling && timeOut <= 1.0f)
        {
            timeOut += Time.deltaTime;
            yield return null;
        }
        if (timeOut >= playerStatsReference.airTimeNoActionTimeout)
        {
            JumpActionOnHold = false;
            yield break;
        }
        jumpTimesCounts -= 1;
        //if (GameSceneManager.instance.settingsSO.HoldJumpEnabled)
        //    rb.linearVelocityY = currentScale * playerStatsReference.jumpForce;
        //else
        rb.linearVelocityY = playerStatsReference.holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost * playerStatsReference.jumpForce;

        JumpActionOnHold = false;

    }
    private void Coyote_JumpAction()
    {
        if (!coyoteJump)
        {
            coyoteJump = true;
            rb.linearVelocityY = playerStatsReference.holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost * playerStatsReference.jumpForce;

        }
    }

    public void RefreshPlayerSetting()
    {
        jumpTimesCounts = playerStatsReference.jumpTimesCounts;
        GravityScale = playerStatsReference.GravityScale;

    }
}
