using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    private const float Gravity = -9.8f;
    Rigidbody2D rb;
    CapsuleCollider2D Collider;
    [Header("Movement Info")]
    [SerializeField] float moveSpeed = 10.0f;
    [SerializeField] float jumpForce = 10.0f;

    [Header("Jumping Info")]
    [SerializeField] float holdJumpMaximumScale = 1.2f;
    [SerializeField] float holdJumpMinimumScale = 0.5f;
    [SerializeField] float ScaleOverTime = 2.0f;
    [SerializeField] float airTimeNoActionTimeout = 0.5f;

    [Header("Optimized Performance")]
    [SerializeField] float coyoteTime = 0.2f;
    [SerializeField] float sidePushForce = 0.5f;
    [SerializeField] float detectDistance = 1.5f;
    [SerializeField] float GravityScale = 7.5f;
    [SerializeField] bool CoyoteTime_Enabled = true;

    [Header("Info Inspector")]
    [SerializeField] float holdJumpTime = 0.0f;
    [SerializeField] float holdJumpScale = 1.0f;
    [SerializeField] int GroundLayerIndex = 0;
    [SerializeField] float fallingTimeFromPlatform = 0.0f;
    [SerializeField] float airtimeNoActionTime = 0;


    [Header("Layer Settings")]
    [SerializeField] LayerMask GroundLayer;

    [Header("Conditions")]
    [SerializeField] bool OnGround = false;
    [SerializeField] bool IsJumpingUp = false;
    [SerializeField] bool IsFalling = false;
    [SerializeField] bool JumpActionOnHold = false;
    [SerializeField] bool nonGroundCollision = false;
    [SerializeField] bool coyoteJump = false;



    private void Awake()
    {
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

        if (!OnGround) return;

        if (Input.GetKey(KeyCode.Space))
        {
            IsJumpingUp = true;
        }
        if (IsJumpingUp)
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

        if (Input.GetKeyUp(KeyCode.Space))
        {
            rb.linearVelocityY = holdJumpScale * jumpForce;
            holdJumpTime = 0.0f;
            holdJumpScale = 1.0f;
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
        }
    }

    void OptimizePerformance()
    {
        if(IsFalling)
        {
            Physics2D.gravity = new Vector2(0, GravityScale * Gravity);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, detectDistance, GroundLayer);
            if (!hit)
            {
                if (!CoyoteTime_Enabled) return;
                if (!Input.GetKey(KeyCode.Space)) return;

                if(fallingTimeFromPlatform <= coyoteTime && !IsJumpingUp)
                {
                    StartCoroutine(Hold_JumpAction(CoyoteTime_Enabled));
                }
                return;
            }
            if(Input.GetKey(KeyCode.Space) && !JumpActionOnHold)
            {
                StartCoroutine(Hold_JumpAction());
            }
        }
        else
        {
            Physics2D.gravity = new Vector2(0, Gravity);
            RaycastHit2D leftHit = Physics2D.Raycast(new Vector2(transform.position.x - Collider.size.x / 2, transform.position.y), Vector2.up, detectDistance, GroundLayer);
            RaycastHit2D rightHit = Physics2D.Raycast(new Vector2(transform.position.x + Collider.size.x / 2, transform.position.y), Vector2.up, detectDistance, GroundLayer);

            if (leftHit && rightHit) return;

            if (leftHit) rb.linearVelocityX += sidePushForce;
            if (rightHit) rb.linearVelocityX -= sidePushForce;
        }

        if (OnGround) return;
        if (Mathf.Abs(rb.linearVelocityX) > 0 && nonGroundCollision)
        {
            Physics2D.gravity = new Vector2(0, GravityScale * Gravity * 5);
            airtimeNoActionTime += Time.deltaTime;
            if (airtimeNoActionTime > airTimeNoActionTimeout) rb.linearVelocityX = 0;
        }
        else
        {
            airtimeNoActionTime = 0.0f;
        }
    }

    IEnumerator Hold_JumpAction(bool CoyoteTimeEnabled = false)
    {
        if(!CoyoteTimeEnabled)
        {

            JumpActionOnHold = true;

            float timeOut = 0.0f;
            while(IsFalling && timeOut <= 1.0f)
            {
                timeOut += Time.deltaTime;
                yield return null;
            }
            if(timeOut >= airTimeNoActionTimeout)
            {
                JumpActionOnHold = false;
                yield break;
            }
            rb.linearVelocityY = jumpForce;
            JumpActionOnHold = false;
        }
        else
        {
            if (coyoteJump) yield break;
            if (nonGroundCollision) yield break;

            coyoteJump = true;
            rb.linearVelocityY = jumpForce;
        }

    }
}
