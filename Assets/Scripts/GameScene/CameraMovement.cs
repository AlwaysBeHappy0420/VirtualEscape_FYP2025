using System.Collections;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] private LayerMask CorpseLayer;

    private void Update()
    {
        
        if(Player.layer == CorpseLayer)
        {
            Player = null;
            Player = GameObject.FindGameObjectWithTag("Player");
        }

        transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y + 1.0f,transform.position.z);
    }
}
