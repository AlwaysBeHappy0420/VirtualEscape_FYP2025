using UnityEngine;

public class CorpseArea : MonoBehaviour
{
    public int CorpseLimit;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            SceneStatus.CorspeLimitInScene = CorpseLimit;
            Debug.Log("Corpse Limit Changed");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        SceneStatus.CorspeLimitInScene = 1;
        Debug.Log("Corpse Limti Normal");
    }
}
