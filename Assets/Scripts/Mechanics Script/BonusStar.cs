using UnityEngine;

public class BonusStar : MonoBehaviour
{
    public float BonusTime = 1.0f;
    private int LayerIndex = 6; //6 is player
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerIndex)
        {
            Reaper.StartTimer += BonusTime;
            //destroy itself after collected
            PlayerStatus.BonusStarCollected++;
            Destroy(this.gameObject);
        }
    }
}
