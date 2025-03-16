using UnityEngine;

public class GrabbableObject : MonoBehaviour
{
    //This is the game object which collides with the trigger
    private GameObject Player;
    // this is to detect if player is grabbing the point or not
    private bool IsGrabbing = false;

    public LayerMask PlayerLayer;
    private int LayerIndex = 6; //6 is Player
    private int SecondLayerIndex = 7; //7 is Corpse

    //since rigidbody is still in working, error may appear due to not completely zero, tolerance should be considered.
    private double Tolerance = 0.00000005f;

    private ContactPoint2D[] ContactPoints;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player = collision.gameObject;
        if(Player.CompareTag("Player"))
        {
            Debug.Log("PlayerIN");
            
        }
        else
        {
            return;
        }
        //player need to press F and can grab only once
        if (Input.GetKey(KeyCode.F) &&!IsGrabbing)
        {
            //Stick the player at the point he is
            Player.GetComponent<PlayerControl>().enabled = false;
            Player.GetComponent<TargetJoint2D>().enabled = true;
            IsGrabbing = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Player = collision.gameObject;
        if (Player.CompareTag("Player"))
        {
            Debug.Log("PlayerStay");
            
        }
        else
        {
            return;
        }
        //player need to press F and can grab only once
        if (Input.GetKey(KeyCode.F) && !IsGrabbing)
        {
            //Stick the player at the point he is
            Player.GetComponent<PlayerControl>().enabled = false;
            Player.GetComponent<TargetJoint2D>().enabled = true;
            IsGrabbing = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Player = collision.gameObject;

        if (Player.layer != LayerIndex)
        {
            Player = null;
            Debug.Log("Return First, I cannot get this object layer");
            return;
        }
        

        //Set the player velocity to zero, this should be avoiding the next if statement to return a void value by stopping the player movement
        if (Player.GetComponent<TargetJoint2D>().enabled)
        {
            Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        //if player is still moving (movement bigger than tolerance value), and he is grabbing, then this should not be considered as grabbed and stopped
        if ((Player.GetComponent<Rigidbody2D>().linearVelocityX > Tolerance || Player.GetComponent<Rigidbody2D>().linearVelocityY > Tolerance) && IsGrabbing)
        {
            return;
        }
        else
        {
            if (IsGrabbing)
                Debug.Log("Sucessfully Grabbed");
            else
                Debug.Log("In but not grab");
        }
        
        //if player is stopped at the grab point, he may proceed to jump at that moment.
        //Jump can be failed due to rigidbody issue.
        if(Input.GetKey(KeyCode.Space)&& IsGrabbing)
        { 
            Player.GetComponent<PlayerControl>().enabled = true;
            Player.GetComponent<TargetJoint2D>().enabled = false;
            Player.GetComponent<Rigidbody2D>().AddForce(new Vector3(0, 10, 0), ForceMode2D.Impulse);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //After player has left the collision, reset all 
        Player = collision.gameObject;
        if (Player.layer != LayerIndex || Player.layer != SecondLayerIndex)
        {
            return;
        }
        Player.GetComponent<TargetJoint2D>().enabled = false;
        Player = null;
        Player.GetComponent<PlayerControl>().enabled = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player = collision.gameObject;
        if (Player.CompareTag("Player"))
        {
            Debug.Log("Player Exit");
        }
        else
        {
            return;
        }

        Player.GetComponent<PlayerControl>().enabled = true;
        IsGrabbing = false;
    }
}
