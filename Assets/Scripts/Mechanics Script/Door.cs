using UnityEngine;

public class Door : MonoBehaviour
{
    //to define which pressure plate is the siwtch
    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    //controlling the open/close by animation
    [SerializeField]private Vector3 CurrentPosition;
    private float Height = 10.0f;

    private void Start()
    {
        CurrentPosition = transform.position;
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
        {
            if (transform.position.y <= CurrentPosition.y + Height)
                transform.position += new Vector3(0, 5 * Time.deltaTime, 0);
        }
        else
        {
            if (transform.position.y >= CurrentPosition.y)
            {
                transform.position -= new Vector3(0, 5 * Time.deltaTime, 0);
            }
        }
    }

}
