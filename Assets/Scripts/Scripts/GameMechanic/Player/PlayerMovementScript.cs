
using System.Collections;
using NaughtyAttributes.Test;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovementScript : MonoBehaviour
{
    public string PlayerName;
    private const float Gravity = -9.8f;
    Rigidbody2D rb;
    CapsuleCollider2D Collider;
    public PlayerSO playerStatsReference;
    private KeyCode NormalJump = KeyCode.W;

    private Animator animator;

    [HideInInspector] public bool DoubleJumpEnabled = false;

    [Header("Info Inspector")]
    [SerializeField] float holdJumpScale = 1.0f;
    [SerializeField] float fallingTimeFromPlatform = 0.0f;
    [SerializeField] bool InstantFall = false;
    [SerializeField] int jumpTimesCounts = 1;
    [SerializeField] float GravityScale = 7.5f;
    [SerializeField] float Margin = 0.1f;
    [SerializeField] float GroundDetectMargin = 2.05f;

    [Header("Conditions")]
    [SerializeField] bool OnGround = false;
    [SerializeField] bool IsJumpingUp = false;
    [SerializeField] bool IsFalling = false;
    [SerializeField] bool IsRunning = false;
    [SerializeField] bool JumpActionOnHold = false;
    [SerializeField] bool coyoteJump = false;
    public static PlayerMovementScript instance;

    private void Awake()
    {
        instance = this;
        PlayerName = gameObject.name;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        Collider = GetComponent<CapsuleCollider2D>();
        Physics2D.gravity = new Vector2(0, Gravity);
        rb.linearDamping = 0.5f;
    }

    private void Start()
    {
        GravityScale = playerStatsReference.GravityScale;
    }
    void Update()
    {
        if (!GameSceneManager.instance.GameStarted) return;
        if (GameSceneManager.instance.GamePaused) return;
        CheckCondition();
        PlayerInput();
        AnimatorInput();
        //////

        void CheckCondition()
        {
            // if (Physics2D.Raycast(transform.position, Vector2.down, Collider.size.y / 2 + 0.01f, GameSceneManager.instance.GroundLayerIndex) ||
            // Physics2D.Raycast(transform.position, Vector2.down, Collider.size.y / 2 + 0.01f, GameSceneManager.instance.CorpseLayerIndex) ||
            // Physics2D.Raycast(transform.position, Vector2.down, Collider.size.y / 2 + 0.01f, GameSceneManager.instance.ObstacleLayerIndex))
            // {
            //     OnGround = true;
            //     coyoteJump = false;
            //     fallingTimeFromPlatform = 0;
            //     if (!DoubleJumpEnabled) jumpTimesCounts = 1;
            //     else jumpTimesCounts = 2;
            //     //fix your camera smooth then set this setplayer ground list again by Lee 10/Sept/2025
            //     //GameSceneManager.instance.SetPlayerGroundList(collision.collider.gameObject);

            // }
            if (!GetIfPlayerTouchingLayer(GameSceneManager.instance.GroundLayer)
                && !GetIfPlayerTouchingLayer(GameSceneManager.instance.CorpseLayer)
                && !GetIfPlayerTouchingLayer(GameSceneManager.instance.ObstacleLayer))
            {
                OnGround = false;
                fallingTimeFromPlatform += Time.deltaTime;
            }

            if (rb.linearVelocityX <= -Margin || rb.linearVelocityX >= Margin)
            {
                IsRunning = true;
                if (rb.linearVelocityX <= -Margin) transform.localScale = new Vector3(-1, 1, 1);
                else transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                IsRunning = false;
            }

            if (rb.linearVelocityY <= -Margin)
            {
                IsJumpingUp = false;
                IsFalling = true;
            }
            else if (rb.linearVelocityY >= Margin)
            {
                IsJumpingUp = true;
                IsFalling = false;
            }
            else
            {
                IsFalling = false;
            }
        }

        void PlayerInput()
        {
            if (GameSceneManager.instance.eventInfo.enableChangeGravityDirection)
            {
                rb.linearVelocityX = Input.GetAxisRaw("Horizontal") * playerStatsReference.moveSpeed;
                rb.linearVelocityY = Input.GetAxisRaw("Vertical") * playerStatsReference.moveSpeed;
                return;
            }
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
                if (Input.GetKey(KeyCode.S))
                {
                    InstantFall = true;
                }
                if (Input.GetKeyUp(KeyCode.S))
                {
                    InstantFall = false;
                }
            }

            void ResetGravity()
            {
                GravityScale = playerStatsReference.GravityScale;
                rb.gravityScale = 1;
            }
        }

        void AnimatorInput()
        {
            animator.SetFloat("_veloY", rb.linearVelocityY);
            animator.SetBool("IsRunning", IsRunning);
            animator.SetFloat("_landDistance", CheckForGroundDistance());
        }

        float CheckForGroundDistance()
        {
            if (OnGround) return 0.01f;

            float maxDistance = 10.0f;
            RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - Collider.size.y / 2), Vector2.down, maxDistance, GameSceneManager.instance.GroundLayer);

            if (hit.collider != null)
            {
                float estimatedDistance = 0.0f;

                if (hit.distance <= 1)
                {
                    estimatedDistance = 1.0f;
                }
                else
                {
                    estimatedDistance = hit.distance;
                }
                return estimatedDistance;
            }
            return maxDistance;
        }
    }

    private void FixedUpdate()
    {
        OptimizePerformance();

        void OptimizePerformance()
        {

            if (IsFalling)
            {
                rb.gravityScale = CheckForGroundDistance();
                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, playerStatsReference.detectDistance * 0.1f, GameSceneManager.instance.GroundLayer);
                if (!hit)
                {
                    if (!playerStatsReference.CoyoteTime_Enabled) return;
                    if (!Input.GetKey(NormalJump)) return;


                    if (fallingTimeFromPlatform <= playerStatsReference.coyoteTime)
                    {
                        Coyote_JumpAction();
                    }

                    return;
                }
                if (Input.GetKey(NormalJump) && !JumpActionOnHold)
                {
                    StartCoroutine(Hold_JumpAction());
                }
            }

            if (IsJumpingUp)
            {
                RaycastHit2D leftHit = Physics2D.Raycast(new Vector2(transform.position.x - Collider.size.x / 2, transform.position.y), Vector2.up, playerStatsReference.detectDistance, GameSceneManager.instance.GroundLayer);
                RaycastHit2D rightHit = Physics2D.Raycast(new Vector2(transform.position.x + Collider.size.x / 2, transform.position.y), Vector2.up, playerStatsReference.detectDistance, GameSceneManager.instance.GroundLayer);

                if (leftHit && rightHit) return;

                if (leftHit) rb.linearVelocityX += playerStatsReference.sidePushForce;
                if (rightHit) rb.linearVelocityX -= playerStatsReference.sidePushForce;
            }

            if (InstantFall)
            {
                rb.linearVelocityY -= playerStatsReference.InstantFallForce;
            }

            if (rb.linearVelocityY > playerStatsReference.maximumLinearVelocityY)
            {
                rb.linearVelocityY = playerStatsReference.maximumLinearVelocityY;
            }
            else if (rb.linearVelocityY < playerStatsReference.minimumLinearVelocityY)
            {
                rb.linearVelocityY = playerStatsReference.minimumLinearVelocityY;
            }

            float CheckForGroundDistance()
            {
                if (OnGround) return 1.0f;

                float maxDistance = 10.0f;
                RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - Collider.size.y / 2), Vector2.down, maxDistance, GameSceneManager.instance.GroundLayer);

                if (hit.collider != null)
                {
                    float estimatedDistance = 0.0f;

                    if (hit.distance <= 1)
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
            void Coyote_JumpAction()
            {
                if (!coyoteJump)
                {
                    coyoteJump = true;
                    rb.linearVelocityY = playerStatsReference.holdJumpMaximumScale * playerStatsReference.DoubleJumpBoost * playerStatsReference.jumpForce;
                }
            }

        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        switch (collision.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.GroundLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == GameSceneManager.instance.ObstacleLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                GroundCheckFunction(n);
                break;
        }

        void GroundCheckFunction(int layerIndex)
        {

            RaycastHit2D _slopeHit = Physics2D.Raycast(transform.position, Vector2.down, playerStatsReference.detectDistance * 5, GameSceneManager.instance.GroundLayer);
            float newGroundDetectMargin = GroundDetectMargin;
            if (_slopeHit)
            {
                if (_slopeHit.collider.CompareTag("SlopeGround")) newGroundDetectMargin = 3f;
                else newGroundDetectMargin = GroundDetectMargin;
            }
            foreach (ContactPoint2D contact in collision.contacts)
            {
                Vector2 contactPoint = contact.point;
                if (contactPoint.y > transform.position.y - Collider.size.y / newGroundDetectMargin)
                {
                    continue;
                }

                OnGround = true;
                coyoteJump = false;
                fallingTimeFromPlatform = 0;
                if (!DoubleJumpEnabled) jumpTimesCounts = 1;
                else jumpTimesCounts = 2;
                //fix your camera smooth then set this setplayer ground list again by Lee 10/Sept/2025
                //GameSceneManager.instance.SetPlayerGroundList(collision.collider.gameObject);
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        switch (collision.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.GroundLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == GameSceneManager.instance.ObstacleLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                GroundCheckFunction(n);
                break;
        }

        void GroundCheckFunction(int layerIndex)
        {
            RaycastHit2D _slopeHit = Physics2D.Raycast(transform.position, Vector2.down, playerStatsReference.detectDistance * 5, GameSceneManager.instance.GroundLayer);
            float newGroundDetectMargin = GroundDetectMargin;
            if (_slopeHit)
            {
                if (_slopeHit.collider.gameObject.CompareTag("SlopeGround"))
                {
                    newGroundDetectMargin = 3.0f;
                }
                else newGroundDetectMargin = GroundDetectMargin;
            }
            foreach (ContactPoint2D contact in collision.contacts)
            {
                Vector2 contactPoint = contact.point;
                if (contactPoint.y > transform.position.y - Collider.size.y / newGroundDetectMargin)
                {
                    continue;
                }

                OnGround = true;
                if (!DoubleJumpEnabled) jumpTimesCounts = 1;
                else jumpTimesCounts = 2;
                //fix your camera smooth then set this setplayer ground list again by Lee 10/Sept/2025
                //GameSceneManager.instance.SetPlayerGroundList(collision.collider.gameObject);
            }
        }
    }
    public void RefreshPlayerSetting()
    {
        jumpTimesCounts = playerStatsReference.jumpTimesCounts;
        GravityScale = playerStatsReference.GravityScale;

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="IsDead">true to set player to dead</param>
    /// <param name="KIO">Killed in Obstacles, default is true because player wont die except obstacles </param>
    public void SetPlayerStatus(bool KIO, bool InstantLock = false)
    {
        if (KIO)
        {
            GameEventsManager.TriggerEvent(GameSceneManager._playerDeadEventName, InstantLock);
        }
        //some mannual kill player events
    }

    public bool GetIfPlayerTouchingLayer(LayerMask layer)
    {
        return Collider.IsTouchingLayers(layer);
    }

    void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position,Vector2.down, Color.red);
    }
}
