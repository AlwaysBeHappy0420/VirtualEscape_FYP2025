using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    //controlling the open/close by animation
    [SerializeField]private Animator animator;
    private BoxCollider2D Collider;
    [SerializeField]private float speed = 1f;

    public Sprite ClosedImage;
    public Sprite OpenedImage;

    //this is  a variable that should be checked by developer to see if the door should be opened at first or not, default is always no.
    [SerializeField] private bool Begin_IsOpened = false;

    private void Start()
    {
        //check the boolean and decide to open or to close
        if (!Begin_IsOpened)
        {
            gameObject.GetComponentInParent<SpriteRenderer>().sprite = ClosedImage;
            animator.SetBool("Idle_ClosedDoor", true);
        }
        else if(Begin_IsOpened)
        {
            gameObject.GetComponentInParent<SpriteRenderer>().sprite = OpenedImage;
            animator.SetBool("Idle_OpenedDoor", true);
        }

        
        Collider = gameObject.GetComponent<BoxCollider2D>();

        //to get the script of the pressure plate
        PressureScript = PressurePlate.GetComponent<Pressureplate>();
        if(PressurePlate == null)
        {
            Debug.LogError("There must be a PressurePlate attached to this sript");
        }
    }

    private void Update()
    {
        //to see if PressureScript is null
        if (PressureScript == null)
            return;

        //when begin is closed, when pp is activated should be opening, and deactivated should be closing
        if (!Begin_IsOpened)
        {
            //opening
            if (PressureScript.Activated)
            {
                animator.SetBool("DoorOpening", true);
                //CheckStatus();
                ////this is to terminate until the door collider disappear
                //StartCoroutine(OpeningDoor());
            }
            else
            //closing
            {
                animator.SetBool("DoorOpening", false);

                //CheckStatus();

                ////this is to terminate until the door collider disappear
                //StartCoroutine(ClosingDoor());

            }
        }
        else
        //when begin is opened, when pp is activated should be closing, and deactivated should be opening
        {
            if(PressureScript.Activated)
            {
                animator.SetBool("DoorOpening", false);

                //CheckStatus();

                ////this is to terminate until the door collider disappear
                //StartCoroutine(ClosingDoor());

            }
            else
            {
                animator.SetBool("DoorOpening", true);
                //CheckStatus();

                ////this is to terminate until the door collider disappear
                //StartCoroutine(OpeningDoor());

            }
        }
    }

    // this function is to avoid over large number
    //private void CheckStatus()
    //{
    //    if (Collider.size.y > 2.0f)
    //    {
    //        Collider.size = new Vector2(Collider.size.x, 2);
    //    }
    //    if (Collider.offset.y < 0.0f)
    //    {
    //        Collider.offset = new Vector2(Collider.offset.x, 0);
    //    }
    //    if (Collider.size.y < 0.0f)
    //    {
    //        Collider.size = new Vector2(Collider.size.x, 0);
    //    }
    //    if (Collider.offset.y > 1.0f)
    //    {
    //        Collider.offset = new Vector2(Collider.offset.x, 1);
    //    }
    //}

    //IEnumerator ClosingDoor()
    //{
    //    yield return new WaitForSeconds(1.0f);
    //    if (Collider.size.y >= 0 && Collider.size.y <= 2)
    //        Collider.size += new Vector2(0, speed * Time.deltaTime);

    //    if (Collider.offset.y >= 0 && Collider.offset.y <= 1f)
    //        Collider.offset -= new Vector2(0, speed * Time.deltaTime / 2);
    //}
    //IEnumerator OpeningDoor()
    //{
    //    yield return new WaitForSeconds(1.0f);
    //    if (Collider.size.y >= 0 && Collider.size.y <= 2)
    //        Collider.size -= new Vector2(0, speed * Time.deltaTime);

    //    if (Collider.offset.y >= 0 && Collider.offset.y <= 1)
    //        Collider.offset += new Vector2(0, speed * Time.deltaTime / 2);
    //}

}
