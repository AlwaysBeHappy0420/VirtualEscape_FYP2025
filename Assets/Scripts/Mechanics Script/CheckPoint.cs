using Unity.VisualScripting;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private int LayerIndex = 6; //Player Layer Index

    //whenever player pass through the 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerIndex)
        {
            PlayerStatus.SetPosition(transform.position);
            Debug.Log("Save Point Changed");
        }
    }
}
