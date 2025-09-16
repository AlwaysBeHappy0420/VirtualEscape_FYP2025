using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Obs_Spike : Obstacles
{
    private Vector2 ContactPointDirection;
    public bool _instantLockCorpse = false;
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                PlayerMovementScript.instance.SetPlayerStatus(true);
                ContactPointDirection = SetLatestContactPointPos(other);
                break;
            case int layerindex when layerindex == GameSceneManager.instance.CorpseLayerIndex:
                Activated = true;
                GameObject corpse = other.collider.gameObject;
                corpse.GetComponent<Collider2D>().excludeLayers = GameSceneManager.instance.ObstacleLayer;
                corpse.GetComponent<Collider2D>().sharedMaterial = GameSceneManager.instance.rough;
                float timeToLock;
                if (_instantLockCorpse)
                {
                    timeToLock = 0.3f;
                }
                else
                {
                    timeToLock = corpse.GetComponent<Corpse>()._timeOutLength;
                }
                StartCoroutine(SetFixedRotation(corpse, timeToLock));
                break;
        }
    }

    IEnumerator SetFixedRotation(GameObject corpse, float Time)
    {
        corpse.GetComponent<Rigidbody2D>().AddTorque(ContactPointDirection.x * 5f, ForceMode2D.Impulse);
        yield return new WaitForSeconds(Time);
        corpse.GetComponent<Corpse>()._lockDecided = true;
        corpse.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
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
