using UnityEngine;

public class PressurePlateSecond : MonoBehaviour
{
    [Tooltip("Put in which trap you want to connect with")]
    public GameObject ObjectToBeConnectedWith;

    //this is a boolean to detect if there is something touching it
    public bool Activated;
}
