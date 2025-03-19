using UnityEngine;

public class Statue : MonoBehaviour
{
    public int CorpseLimit;

    //Change limit for only once
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            SceneStatus.CorspeLimitInScene = CorpseLimit;
            Debug.Log("Corpse Limit Changed");
        }
    }
}
