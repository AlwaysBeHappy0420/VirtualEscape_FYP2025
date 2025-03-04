using UnityEngine;

public class Pressureplate : MonoBehaviour
{
    [Tooltip("Put in which trap you want to connect with")]
    public GameObject ObjectToBeConnectedWith;

    private int ObjectLayerIndex = 6; //6 == player layer
    private int ObjectSecondLayerIndex = 7; // 7 is corpse

    //this is a boolean to detect if there is something touching it
    public bool Activated;

    //this is a variable to hold the collision object
    private GameObject Object;

    private void OnCollisionStay2D(Collision2D collision)
    {
        Object = collision.gameObject;

        if (collision.gameObject.layer == ObjectLayerIndex)
            Activated = true;

        if (collision.gameObject.layer == ObjectSecondLayerIndex)
            Activated = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Object = null;
        if (collision.gameObject.layer == ObjectLayerIndex)
        {
            Activated = false;
        }
        if(collision.gameObject.layer == ObjectSecondLayerIndex)
        {
            Activated = false;
        }
    }

}
