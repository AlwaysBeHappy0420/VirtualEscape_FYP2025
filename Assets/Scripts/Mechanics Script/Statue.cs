using Unity.VisualScripting;
using UnityEngine;

public class Statue : MonoBehaviour
{
    public int CorpseLimit;
    //Change limit for only once
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            SceneStatus.CorpseLimitInScene = CorpseLimit;
            Debug.Log("Corpse Limit Changed");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            SceneStatus.CorpseLimitInScene = 1;
            Debug.Log("Corpse Limit Reset");
        }
    }
}
