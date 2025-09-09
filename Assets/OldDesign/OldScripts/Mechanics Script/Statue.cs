using Unity.VisualScripting;
using UnityEngine;

public class Statue : MonoBehaviour
{
    [SerializeField]
    GameObject EffectPrefab;

    private GameObject Effect;
    [SerializeField]
    private GameObject Light;

    public int AdditionalCorpse;
    //Change limit for only once
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            //Open Statue UI
            SceneStatus.AdditionalCorpseLimit = AdditionalCorpse;
            Debug.Log("Corpse Limit Changed");
            Light.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.layer ==6)
        {
            if(Effect == null)
            Effect = Instantiate(EffectPrefab, collision.transform.position, Quaternion.identity);
            Effect.transform.position = collision.transform.position;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            //close statue UI
            if(Effect!= null)
            Destroy(Effect);
            SceneStatus.AdditionalCorpseLimit = 0;
            Debug.Log("Corpse Limit Reset");
            Light.SetActive(false);
        }
    }
}
