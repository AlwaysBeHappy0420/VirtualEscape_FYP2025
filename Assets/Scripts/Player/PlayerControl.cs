using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    //this sctipt is to get inputs from player, and mostly in private to avoid misusage.


    public bool Started = false;
    //this variable is to control move speed
    [SerializeField] private float MoveSpeed = 10.0f;

    // this variable is to control jumpforce
    [SerializeField] private float Jumpforce = 3f;

    public bool IsJumping;
    public bool IsFalling;
    public bool IsRunning;
    public bool IsIdle;

    //this variable is to hold player rigidbody 2d
    private Rigidbody2D rb;

    //this variable is to check if player is standing on ground;
    public LayerMask GroundLayer;
    private float GroundCheckDistance = 0.1f;

    public bool IsMovingRight = true;


    private void Start()
    {
        StartCoroutine(Wait());
        //this is to get player rigid body
        rb = transform.GetComponent<Rigidbody2D>();
    }


    private void Update() 
    {
        if (!Started)
            return;
        Control();
        StatusCheck();

        //setting limit to how high player can jump
        if(rb.linearVelocityY > 10.0f)
        {
            rb.linearVelocityY = 5.0f;
        }
        if(rb.linearVelocityX > 6.0f)
        {
            rb.linearVelocityX = 5.0f;
        }


        //if(Input.GetKey(KeyCode.R))
        //{
        //    Reset();
        //}
    }

    private void FixedUpdate()
    {
        if (!Started)
            return;
        JumpControl();
    }


    //this function is to control player sprite movement
    private void Control()
    {
        //this variable is to collect the direction of X-axis
        Vector2 Direction = new Vector2(Input.GetAxis("Horizontal") * MoveSpeed * Time.deltaTime, 0);

        if(Direction == Vector2.zero)
        {
            rb.linearVelocity = new Vector2(0,rb.linearVelocityY);
        }

        if(rb.linearVelocityX > 0.0f && rb.linearVelocityX<=0.5f)
        {
            //Start running Burst
            rb.AddForce(3 * Direction, ForceMode2D.Impulse);
        }
        rb.AddForce(Direction, ForceMode2D.Impulse);
        //transform.position += Direction;

        if(Input.GetAxis("Horizontal") < 0.0f)
        {
            IsMovingRight = false;
        }
        else if (Input.GetAxis("Horizontal") > 0.0f)
        {
            IsMovingRight = true;
        }

        Flip(IsMovingRight);

        if(!IsGrounded())
        {
            IsRunning = false;
            IsIdle = false;
            return;
        }

        if(Input.GetAxis("Horizontal") != 0.0f)
        {
            IsRunning = true;
            IsIdle = false;
        }
        else
        {
            IsRunning = false;
        }
    }

    private void JumpControl()
    {
        if (IsGrounded())
            if (Input.GetKey(KeyCode.Space))
            {
                //this is to describe how high player can jump
                Vector3 Jumping = new Vector3(0, Jumpforce, 0);

                //this is to add force to player;
                rb.AddForce(Jumping, ForceMode2D.Impulse);
            }

        //is Jumping Aniamtion

        if(IsFalling)
            rb.gravityScale = 5;
        else
            rb.gravityScale = 1;
    }

    private void StatusCheck()
    {
        //if force is added to up then is jumping
        if (rb.linearVelocityY > 0)
        {
            IsJumping = true;
            IsIdle = false;
        }
        else
        {
            IsJumping = false;
        }

        //if force is added to down then is falling
        if (rb.linearVelocityY < 0)
        {
            IsFalling = true;
            IsIdle = false;
        }
        else
        {
            IsFalling = false;
        }

        //if nothing is doing then is idle
        if (IsJumping) return;
        if (IsFalling) return;
        if (IsRunning) return;
        if(!gameObject.CompareTag("Corpse"))
        {
            IsIdle = true;
        }
    }


    public bool IsGrounded()
    {
        if (Physics2D.BoxCast(transform.position, new Vector2(0.5f, 1.5f), 0, -transform.up, GroundCheckDistance, GroundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Flip(bool FacingRight)
    {
        //rotating player by changing Y axis rotation to 180
        if(!FacingRight)
            transform.rotation = Quaternion.Euler(new Vector3(transform.rotation.x,180,transform.rotation.z));
        else
            transform.rotation = Quaternion.Euler(new Vector3(transform.rotation.x, 0 , transform.rotation.z));
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.0f);
        Started = true;
        yield break;
    }

    private void Reset()
    {
        GameObject[] Players;
        GameObject[] Corpse;
        Players = GameObject.FindGameObjectsWithTag("Player");
        Corpse = GameObject.FindGameObjectsWithTag("Corpse");
        SceneStatus.PlayerOwnedCorpseCountInScene = 0;
        SceneStatus.CorpseLimitInScene = 1;
        
        for(int i = 0;i<Players.Length; i++)
            Destroy(Players[i]);

        for (int i = 0; i < Corpse.Length; i++)
            Destroy(Corpse[i]);
    }
}
