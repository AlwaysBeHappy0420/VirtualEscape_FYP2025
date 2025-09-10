using System.ComponentModel;
using UnityEngine;

public abstract class Obstacles : MonoBehaviour
{
    public bool Activated = false;
    public bool Destroyable = false;
    protected abstract void OnCollisionEnter2D(Collision2D other);

    protected abstract void OnCollisionExit2D(Collision2D other);

    protected abstract void OnTriggerEnter2D(Collider2D other);

    protected abstract void OnTriggerExit2D(Collider2D collision);

    protected virtual void ExecuteExtraAction()
    {
    }
    
}
