using UnityEngine;

public class Door : MonoBehaviour
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    //controlling the open/close by animation
    [SerializeField]private Animator animator;

    private void Start()
    {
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


        if (PressureScript.Activated)
            animator.SetBool("Activated", true);
        else
            animator.SetBool("Activated", false);

    }

}
