using UnityEngine;

public class Statue : MonoBehaviour
{
    public int CorpseLimit;
    private bool once = false;

    private void Update()
    {
        if(SceneStatus.CorspeCountInScene > CorpseLimit)
        {
            once = false;
            SceneStatus.CorspeLimitInScene = 1;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (once)
        {
            return;
        }
        if (collision.gameObject.layer == 6)
        {
            SceneStatus.CorspeLimitInScene = CorpseLimit;
            Debug.Log("Corpse Limit Changed");
            once = true;
        }
    }
}
