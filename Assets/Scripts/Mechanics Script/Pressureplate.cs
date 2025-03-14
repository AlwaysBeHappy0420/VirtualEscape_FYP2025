using UnityEngine;

public class Pressureplate : MonoBehaviour
{
    [Tooltip("Put in which trap you want to connect with")]
    public GameObject ObjectToBeConnectedWith;

    [Tooltip("Tick this when it only works for ON/OFF")]
    public bool Toggle;

    private int ObjectLayerIndex = 6; //6 == player layer
    private int ObjectSecondLayerIndex = 7; // 7 is corpse

    //this is a boolean to detect if there is something touching it
    public bool Activated;

    //this is a variable to hold the collision object
    private GameObject Object;

    [SerializeField] private Animator animator;
    private void Update()
    {
        if(Toggle)
        {
            transform.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        animator.SetBool("IsPressed", true);
        Object = collision.gameObject;

        if (Object.layer == ObjectLayerIndex)
            Activated = true;

        if (Object.layer == ObjectSecondLayerIndex)
            Activated = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Object = null;
        animator.SetBool("IsPressed", false);
        if (collision.gameObject.layer == ObjectLayerIndex)
        {
            Activated = false;
        }
        if(collision.gameObject.layer == ObjectSecondLayerIndex)
        {
            Activated = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Object = collision.gameObject;

        if (Activated)
        {
            animator.SetBool("IsPressed", true);
        }
        else
        {
            animator.SetBool("IsPressed", false);
        }

        if (Object.layer == ObjectLayerIndex)
            Activated = !Activated;

        if (Object.layer == ObjectSecondLayerIndex)
            Activated = !Activated;
    }


}
