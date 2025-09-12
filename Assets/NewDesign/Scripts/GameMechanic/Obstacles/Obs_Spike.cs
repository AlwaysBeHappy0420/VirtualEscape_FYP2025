using UnityEngine;

public class Obs_Spike : Obstacles
{
    private Vector2 ContactPointDirection;
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                PlayerMovementScript.instance.SetPlayerStatus(true);
                GetComponent<Collider2D>().isTrigger = true;
                ContactPointDirection = SetLatestContactPointPos(other);
                Activated = true;
                break;
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        other.TryGetComponent<Corpse>(out Corpse corpse);
        if (corpse == null) return;

        switch (other.gameObject.name)
        {
            case string name when name == corpse.CorpseName:
                if (ContactPointDirection == null) return;
                corpse.gameObject.GetComponent<Rigidbody2D>().AddTorque(ContactPointDirection.x * 0.75f, ForceMode2D.Impulse);
                break;
        }
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
        other.TryGetComponent<Corpse>(out Corpse corpse);
        if (corpse == null) return;

        switch (other.gameObject.name)
        {
            case string name when name == corpse.CorpseName:
                GetComponent<Collider2D>().isTrigger = false;
                Activated = false;
                break;
        }
    }

    private Vector2 SetLatestContactPointPos(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.point.x > transform.position.x)
            {
                return Vector2.right;
            }
            else return Vector2.left;
        }
        return Vector2.zero;
    }
}
