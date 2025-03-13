using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject Player;

    private void Update()
    {
        
        if(Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }
        
        if (Player.gameObject.CompareTag("Corpse"))
        {
            Player = null;
        }

        transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y + 1.0f,transform.position.z);
    }
}
