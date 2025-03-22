using Unity.VisualScripting;
using UnityEngine;

public class Statue : MonoBehaviour
{
    public int AdditionalCorpse;
    //Change limit for only once
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            //Open Statue UI
            SceneStatus.AdditionalCorpseLimit = AdditionalCorpse;
            Debug.Log("Corpse Limit Changed");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            //close statue UI
            SceneStatus.AdditionalCorpseLimit = 0;
            Debug.Log("Corpse Limit Reset");
        }
    }
}
