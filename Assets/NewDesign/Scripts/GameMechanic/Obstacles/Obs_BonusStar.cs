using UnityEngine;

public class Obs_BonusStar : Obstacles
{
    protected override void OnCollisionEnter2D(Collision2D other)
    {

    }

    protected override void OnCollisionExit2D(Collision2D other)
    {

    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerMovementScript>(out PlayerMovementScript player)) return;
        GameSceneManager.instance.achievedBonusStar++;
        Destroy(gameObject, 1.0f);
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {

    }

    void OnDestroy()
    {
        //play animation??
    }
}
