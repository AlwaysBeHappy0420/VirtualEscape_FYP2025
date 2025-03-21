using System.Collections;
using UnityEngine;

public class Belt : MonoBehaviour
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    [Tooltip("This controls the speed of the belt")]
    [Range(1,10f)]
    public float BeltSpeed = 1.0f;

    [Tooltip("This control the direction of the belt, Choose Only -1 or 1 ")]
    [Range(-1,1)]
    public int Direction = 1;

    //To adjust the raycast length
    [SerializeField] private float Length;

    //to detect only player and corpse
    [SerializeField] private LayerMask Player_CorpseLayer;
    RaycastHit2D[] hitObjects;

    //this is a variable that should controlled by developer to decide if the belt should work or not, default is no
    [SerializeField] private bool IsAlwaysMoving = false;


    private void Start()
    {
        Length = transform.localScale.x;
        if (PressurePlate == null)
            return;
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
        
    }

    private void Update()
    {
        if(IsAlwaysMoving)
        {
            hitObjects = Physics2D.RaycastAll(new Vector2(transform.position.x - Length / 2, transform.position.y + 0.75f), Vector2.right, Length, Player_CorpseLayer);

            foreach (RaycastHit2D hit in hitObjects)
            {
                if (!hit)
                {
                    return;
                }
                if (hit.collider.gameObject != null)
                {
                    hit.transform.position += new Vector3(BeltSpeed * Direction * Time.deltaTime, 0, 0);
                }
            }
        }

        //to see if PressureScript is null
        if (PressureScript == null)
         return;

        if (PressureScript.Activated)
        {
            hitObjects = Physics2D.RaycastAll(new Vector2(transform.position.x - Length / 2, transform.position.y + 0.75f), Vector2.right,Length, Player_CorpseLayer);

            foreach (RaycastHit2D hit in hitObjects)
            {
                if (!hit)
                {
                    return;
                }
                if (hit.collider.gameObject != null)
                {
                    hit.transform.position += new Vector3(BeltSpeed * Direction * Time.deltaTime, 0, 0);
                }
            }
        }
    }

    //private void OnCollisionStay2D(Collision2D collision)
    //{
    //    //to see what is on the belt
    //    Object = collision.gameObject;

    //    //need something to be on the pressure plate
    //    if (PressureScript.Activated)
    //    {
    //        Object.transform.position += new Vector3(BeltSpeed * Direction, 0, 0);
    //    }
    //}

    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if(PressureScript.Activated)
    //    Object.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(1.0f * BeltSpeed, 0), ForceMode2D.Impulse);
    //    Object = null;
    //}
}
