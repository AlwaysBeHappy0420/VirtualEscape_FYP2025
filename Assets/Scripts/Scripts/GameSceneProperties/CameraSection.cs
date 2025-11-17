using Unity.Cinemachine;
using UnityEngine;

public class CameraSection : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject cinemachine = GameObject.FindGameObjectWithTag("Cinemachine");
        cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = this.gameObject.GetComponent<Collider2D>();
    }
}
