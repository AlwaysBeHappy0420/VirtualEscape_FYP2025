using Unity.Cinemachine;
using UnityEngine;

public class CameraSection : MonoBehaviour
{
    public GameObject Collider;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player")) return;

        if(Collider== null)
        {      
            GameObject cinemachine = GameObject.FindGameObjectWithTag("Cinemachine");
            cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = this.gameObject.GetComponent<Collider2D>();
            return;
        }

            GameObject cinemachine1 = GameObject.FindGameObjectWithTag("Cinemachine");
            cinemachine1.GetComponent<CinemachineConfiner2D>().BoundingShape2D = Collider.GetComponent<Collider2D>();
        
    }
}