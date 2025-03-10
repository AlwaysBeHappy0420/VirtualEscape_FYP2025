using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    //this sctipt is to get inputs from player, and mostly in private to avoid misusage.


    private bool Started = false;
    //this variable is to control move speed
    [SerializeField] private float MoveSpeed = 10.0f;

    // this variable is to control jumpforce
    [SerializeField] private float Jumpforce = 4f;

    //private bool IsJumping;
    private bool IsFalling;

    //this variable is to hold player rigidbody 2d
    private Rigidbody2D rb;

    //this variable is to check if player is standing on ground;
    public LayerMask GroundLayer;
    private float GroundCheckDistance = 0.1f;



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
    }

    private void FixedUpdate()
    {
        JumpControl();
    }


    //this function is to control player sprite movement
    private void Control()
    {
        //this variable is to collect the direction of X-axis
        Vector3 Direction = new Vector3(Input.GetAxis("Horizontal") * MoveSpeed * Time.deltaTime, 0, 0);

        transform.position += Direction;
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
        if (rb.linearVelocityY > 0)
        {
            //IsJumping = true;
        }
        else
        {
            //IsJumping = false;
        }
        if (rb.linearVelocityY < 0)
        {
            IsFalling = true;
        }
        else
        {
            IsFalling = false;
        }

    }


    private bool IsGrounded()
    {
        if (Physics2D.BoxCast(transform.position, new Vector2(0.5f, 4.0f), 0, -transform.up, GroundCheckDistance, GroundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawCube(transform.position, new Vector3(0.5f, 4.0f, 1));
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(2.0f);
        Started = true;
    }
}
