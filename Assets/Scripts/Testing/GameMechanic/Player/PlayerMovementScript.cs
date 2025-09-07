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


    float moveSpeed = 10.0f;
    float jumpForce = 10.0f;

    private KeyCode NormalHold = KeyCode.W;
    private KeyCode Jump = KeyCode.Space;
    float holdJumpMaximumScale = 1.2f;
    float holdJumpMinimumScale = 0.5f;
    float ScaleOverTime = 2.0f;
    float airTimeNoActionTimeout = 0.5f;
    int jumpTimesCount = 1;
    bool holdJumpEnabled = true;
    bool CoyoteTime_Enabled = true;


    float coyoteTime = 0.2f;
    float sidePushForce = 0.5f;
    float detectDistance = 1.5f;
    float GravityScale = 7.5f;
    float InstantFallForce = 10.0f;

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
        moveSpeed = playerStatsReference.moveSpeed;
        jumpForce = playerStatsReference.jumpForce;

        holdJumpMaximumScale = playerStatsReference.holdJumpMaximumScale;
        holdJumpMinimumScale = playerStatsReference.holdJumpMinimumScale;
        ScaleOverTime = playerStatsReference.ScaleOverTime;
        airtimeNoActionTime = playerStatsReference.airTimeNoActionTimeout;
        holdJumpEnabled = GameSceneManager.instance.settingsSO.HoldJumpEnabled;
        InstantFallForce = playerStatsReference.InstantFallForce;
        CoyoteTime_Enabled = playerStatsReference.CoyoteTime_Enabled;
        jumpTimesCount = playerStatsReference.jumpTimesCounts;

        coyoteTime = playerStatsReference.coyoteTime;
        sidePushForce = playerStatsReference.sidePushForce;
        detectDistance = playerStatsReference.detectDistance;
        GravityScale = playerStatsReference.detectDistance;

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

        rb.linearVelocityX = Input.GetAxisRaw("Horizontal") * moveSpeed;
        ResetGravity();
        InstantFallFunc();

        //below should hold only jump action
        if (!DoubleJumpEnabled)
        {
            if (!OnGround) return;
        }

        if(holdJumpEnabled) HoldJumpFunc();
        else NormalJumpFunc();


        void HoldJumpFunc()
        {
            if (Input.GetKeyDown(Jump))
            {
                HoldingJump = true;
                holdJumpTime = 0.0f;
                if (OnGround) holdJumpScale = holdJumpMinimumScale;
                else holdJumpScale = holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost;
            }

            if (HoldingJump)
            {
                holdJumpTime += Time.deltaTime;
                if (holdJumpScale <= holdJumpMaximumScale)
                {
                    holdJumpScale = holdJumpTime * ScaleOverTime;
                    if (holdJumpScale <= holdJumpMinimumScale)
                    {
                        holdJumpScale = holdJumpMinimumScale;
                    }
                }
            }

            if(Input.GetKeyUp(Jump))
            {
                jumpAction();
                HoldingJump = false;
            }
        }

        void NormalJumpFunc()
        {
            if (Input.GetKey(NormalHold))
            {
                holdJumpTime += Time.deltaTime;
                if (holdJumpScale <= holdJumpMaximumScale)
                {
                    holdJumpScale = holdJumpTime * ScaleOverTime;
                    if (holdJumpScale <= holdJumpMinimumScale)
                    {
                        holdJumpScale = holdJumpMinimumScale;
                    }
                }
            }
            else
            {
                holdJumpTime = 0.0f;
                if (OnGround) holdJumpScale = holdJumpMinimumScale;
                else holdJumpScale = holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost;
            }
            if (Input.GetKeyDown(Jump))
            {
                jumpAction();
            }
        }

        void jumpAction()
        {
            if (jumpTimesCount > 0)
            {
                jumpTimesCount -= 1;
                rb.linearVelocityY = holdJumpScale * jumpForce;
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
            if (!DoubleJumpEnabled) jumpTimesCount = 1;
            else jumpTimesCount = 2;
        }
    }

    void OptimizePerformance()
    {
        if (IsFalling)
        {
            Physics2D.gravity = new Vector2(0, Gravity * CheckForGroundDistance());
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, detectDistance, GroundLayer);
            if (!hit)
            {
                if (!CoyoteTime_Enabled) return;
                if (!Input.GetKey(Jump)) return;

                if (fallingTimeFromPlatform <= coyoteTime && !IsJumpingUp)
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
            RaycastHit2D leftHit = Physics2D.Raycast(new Vector2(transform.position.x - Collider.size.x / 2, transform.position.y), Vector2.up, detectDistance, GroundLayer);
            RaycastHit2D rightHit = Physics2D.Raycast(new Vector2(transform.position.x + Collider.size.x / 2, transform.position.y), Vector2.up, detectDistance, GroundLayer);

            if (leftHit && rightHit) return;

            if (leftHit) rb.linearVelocityX += sidePushForce;
            if (rightHit) rb.linearVelocityX -= sidePushForce;
        }

        if (InstantFall)
        {
            rb.linearVelocityY -= InstantFallForce;
        }

    }

    float CheckForGroundDistance()
    {
        if (OnGround) return 0.0f;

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
            return Mathf.Pow(estimatedDistance, 1.25f);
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
        if (timeOut >= airTimeNoActionTimeout)
        {
            JumpActionOnHold = false;
            yield break;
        }
        jumpTimesCount -= 1;
        if (holdJumpEnabled)
            rb.linearVelocityY = currentScale * jumpForce;
        else
            rb.linearVelocityY = holdJumpScale * jumpForce;

        JumpActionOnHold = false;

    }
    private void Coyote_JumpAction()
    {
        if (!coyoteJump)
        {
            coyoteJump = true;
            rb.linearVelocityY = holdJumpMaximumScale;

        }
    }

    public void RefreshPlayerSetting()
    {
        moveSpeed = playerStatsReference.moveSpeed;
        jumpForce = playerStatsReference.jumpForce;

        holdJumpMaximumScale = playerStatsReference.holdJumpMaximumScale;
        holdJumpMinimumScale = playerStatsReference.holdJumpMinimumScale;
        ScaleOverTime = playerStatsReference.ScaleOverTime;
        airtimeNoActionTime = playerStatsReference.airTimeNoActionTimeout;
        holdJumpEnabled = GameSceneManager.instance.settingsSO.HoldJumpEnabled;
        InstantFallForce = playerStatsReference.InstantFallForce;
        CoyoteTime_Enabled = playerStatsReference.CoyoteTime_Enabled;
        jumpTimesCount = playerStatsReference.jumpTimesCounts;

        coyoteTime = playerStatsReference.coyoteTime;
        sidePushForce = playerStatsReference.sidePushForce;
        detectDistance = playerStatsReference.detectDistance;
        GravityScale = playerStatsReference.detectDistance;

    }
}
