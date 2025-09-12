using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    private KeyCode Jump = KeyCode.Space;

    [HideInInspector] public bool DoubleJumpEnabled = false;

    [Header("Info Inspector")]
    [SerializeField] float holdJumpScale = 1.0f;
    public int GroundLayerIndex { get; private set; }
    public int ObstacleLayerIndex { get; private set; }
    public int CorpseLayerIndex { get; private set; }
    public int PlayerLayerIndex { get; private set; }

    [SerializeField] float fallingTimeFromPlatform = 0.0f;
    [SerializeField] bool InstantFall = false;
    [SerializeField] int jumpTimesCounts = 1;
    [SerializeField] float GravityScale = 7.5f;

    [Header("Conditions")]
    [SerializeField] bool OnGround = false;
    [SerializeField] bool IsJumpingUp = false;
    [SerializeField] bool IsFalling = false;
    [SerializeField] bool JumpActionOnHold = false;
    [SerializeField] bool nonGroundCollision = false;
    [SerializeField] bool coyoteJump = false;

    [Header("Animations Settings")]
    [SerializeField] bool animationPlaying = false;

    [Header("Corpse Setting")]
    [SerializeField] GameObject CorpsePrefab;

    [Header("OptimizePerformance")]
    [SerializeField] PhysicsMaterial2D rough;
    [SerializeField] PhysicsMaterial2D slippery;
    [SerializeField] PhysicsMaterial2D playerRough;
    [HideInInspector] public bool PlayerDead { get; private set; }

    public static PlayerMovementScript instance;
    private void Awake()
    {
        instance = this;
        PlayerName = gameObject.name;
        rb = GetComponent<Rigidbody2D>();
        Collider = GetComponent<CapsuleCollider2D>();
        Physics2D.gravity = new Vector2(0, Gravity);
        int number = GameSceneManager.instance.GroundLayer.value;
        while (number > 1)
        {
            number /= 2;
            GroundLayerIndex++;
        }

        number = GameSceneManager.instance.ObstacleLayer.value;
        while (number > 1)
        {
            number /= 2;
            ObstacleLayerIndex++;
        }

        number = GameSceneManager.instance.CorpseLayer.value;
        while (number > 1)
        {
            number /= 2;
            CorpseLayerIndex++;
        }

        number = GameSceneManager.instance.PlayerLayer.value;
        while (number > 1)
        {
            number /= 2;
            PlayerLayerIndex++;
        }
    }

    private void Start()
    {
        jumpTimesCounts = playerStatsReference.jumpTimesCounts;
        GravityScale = playerStatsReference.GravityScale;
    }
    void Update()
    {
        if (PlayerDead)
        {
            if (!animationPlaying) StartCoroutine(PlayDeadandRespawnAnimation());
            return;
        }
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
            Physics2D.gravity = new Vector2(0, Gravity);
        }
    }

    void CheckCondition()
    {
        if (!GetIfPlayerTouchingLayer(GameSceneManager.instance.GroundLayer)
        && !GetIfPlayerTouchingLayer(GameSceneManager.instance.CorpseLayer)
        && !GetIfPlayerTouchingLayer(GameSceneManager.instance.ObstacleLayer))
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
        switch (collision.collider.gameObject.layer)
        {
            case int n when n == GroundLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == ObstacleLayerIndex:
                GroundCheckFunction(n);
                break;
            case int n when n == CorpseLayerIndex:
                GroundCheckFunction(n);
                break;
            default:
                nonGroundCollision = true;
                Collider.sharedMaterial = slippery;
                collision.collider.sharedMaterial = playerRough;
                break;
        }

        void GroundCheckFunction(int layerIndex)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                Vector2 contactPoint = contact.point;
                if (contactPoint.y > transform.position.y - Collider.size.y / 4)
                {
                    Collider.sharedMaterial = slippery;
                    collision.collider.sharedMaterial = playerRough;
                    nonGroundCollision = true;
                    continue;
                }

                OnGround = true;
                Collider.sharedMaterial = slippery;
                collision.collider.sharedMaterial = rough;
                nonGroundCollision = false;
                coyoteJump = false;
                IsJumpingUp = false;
                fallingTimeFromPlatform = 0;
                if (!DoubleJumpEnabled) jumpTimesCounts = 1;
                else jumpTimesCounts = 2;
                //fix your camera smooth then set this setplayer ground list again by Lee 10/Sept/2025
                //GameSceneManager.instance.SetPlayerGroundList(collision.collider.gameObject);
            }
        }
    }

    void OptimizePerformance()
    {
        if (IsFalling)
        {
            Physics2D.gravity = new Vector2(0, Gravity * CheckForGroundDistance());
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, playerStatsReference.detectDistance,GameSceneManager.instance.GroundLayer);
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="IsDead">true to set player to dead</param>
    /// <param name="KIO">Killed in Obstacles, default is true because player wont die except obstacles </param>
    public void SetPlayerStatus(bool IsDead, bool KIO = true)
    {
        if (KIO)
        {
            PlayerDead = IsDead;
        }
        else
        {
            //some mannual kill player events
        }
    }

    IEnumerator PlayDeadandRespawnAnimation()
    {
        GameObject corpse;
        animationPlaying = true;

        //Set animator to dead to play dead animation

        yield return new WaitUntil(() => GetAnimationDone());

        corpse = PreviewRespawnAnimation();
        //set animator to respawn or play respawn animation

        yield return new WaitUntil(() => GetAnimationDone());

        PreviewDone(corpse);
        SetPlayerStatus(false);
        animationPlaying = false;

    }

    bool GetAnimationDone(/*Animator animator*/)
    {
        //check animation if done
        return true; //for now
    }

    GameObject PreviewRespawnAnimation()
    {
        GameObject corpse = Instantiate(CorpsePrefab);
        corpse.transform.position = transform.position;
        gameObject.GetComponentInChildren<SpriteRenderer>().enabled = false;
        transform.position = SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition;
        GameSceneManager.instance.SetCorpseList(corpse);
        corpse.SetActive(true);

        return corpse;
    }

    void PreviewDone(GameObject corpse)
    {
        gameObject.GetComponentInChildren<SpriteRenderer>().enabled = true;
    }

    public bool GetIfPlayerTouchingLayer(LayerMask layer)
    {
        return Collider.IsTouchingLayers(layer);
    }
}
