using System.Collections;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject Player;

    private void Update()
    {
        Debug.Log(Player.layer);
        
        if(Player.layer == 7)
        {
            Player = null;
            Player = GameObject.FindGameObjectWithTag("Player");
        }
        
        transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y + 1.0f,transform.position.z);
    }
}
