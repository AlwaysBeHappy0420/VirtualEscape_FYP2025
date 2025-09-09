using NUnit.Framework.Constraints;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GO_TriggerScript : MonoBehaviour
{
    //This is the game object which collides with the trigger
    private GameObject Player;
    private float JumpForce = 10.0f;

    private bool IsClimbing = false;

    [SerializeField] private LayerMask PlayerLayer;

    private bool PlayerInRange = false;

    private void Update()
    {
        if (!PlayerInRange)
            return;

        if (!IsOverlapped())
            return;

        if (Input.GetKey(KeyCode.F))
        {
            Player.GetComponent<PlayerControl>().enabled = false;
            Player.GetComponent<TargetJoint2D>().enabled = true;
            IsClimbing = true;
        }

        if(!IsClimbing)
        {
            return;
        }

        if(Input.GetKey(KeyCode.Space))
        {
            Player.GetComponent<PlayerControl>().enabled = true;
            Player.GetComponent<TargetJoint2D>().enabled = false;
            Player.GetComponent<Rigidbody2D>().AddForceY(JumpForce, ForceMode2D.Impulse);
        }
    }

    private bool IsOverlapped()
    {
        return Physics2D.OverlapCircle(transform.position, 0.5f, PlayerLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerInRange = true;
            Player = collision.gameObject;
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerInRange = false;
            Player = null;
        }
    }

}
