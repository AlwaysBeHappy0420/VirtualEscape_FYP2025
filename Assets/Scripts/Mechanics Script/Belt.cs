using System.Collections;
using UnityEngine;

public class Belt : MonoBehaviour
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    [Tooltip("This controls the speed of the belt")]
    [Range(0,0.5f)]
    public float BeltSpeed = 1.0f;

    [Tooltip("This control the direction of the belt, Choose Only -1 or 1 ")]
    [Range(-1,1)]
    public int Direction = 1;

    //this is a variable to hold what object is collide with the belt
    private GameObject Object;

    private int LayerIndex = 6; //6 is player
    private int SecondLayerIndex = 7; // 7 is player

    private void Start()
    {
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
        if (PressurePlate == null)
        {
            Debug.LogError("There must be a PressurePlate attached to this sript");
        }
    }

    private void Update()
    {
        //to see if PressureScript is null
        if (PressureScript == null)
         return;
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        //to see what is on the belt
        Object = collision.gameObject;

        //need something to be on the pressure plate
        if (PressureScript.Activated)
        {
            Object.gameObject.GetComponent<Rigidbody2D>().simulated = false;
            Object.gameObject.GetComponent<Rigidbody2D>().simulated = true;
            Object.transform.position += new Vector3(BeltSpeed * Direction, 0, 0);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(PressureScript.Activated)
        Object.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(1.0f * BeltSpeed, 0), ForceMode2D.Impulse);
        Object = null;
    }
}
