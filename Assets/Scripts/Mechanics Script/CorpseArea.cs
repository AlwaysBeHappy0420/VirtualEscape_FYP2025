using UnityEngine;

public class CorpseArea : MonoBehaviour
{
    public int CorpseLimit;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            SceneStatus.CorspeLimitInScene = CorpseLimit;
            Debug.Log("Corpse Limit Changed");
        }
    }
}
