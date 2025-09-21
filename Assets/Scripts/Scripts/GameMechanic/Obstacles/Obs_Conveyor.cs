using NaughtyAttributes;
using NaughtyAttributes.Test;
using Unity.Collections;
using UnityEngine;

public class Obs_Conveyor : Obstacles
{
    private enum Direction
    {
        LEFT,
        RIGHT
    }

    [SerializeField] Direction direction;
    [SerializeField] LayerMask InteractableLayers;

    float ConveySpeed;
    [SerializeField] bool manualControlSpeed = false;
    [SerializeField, ShowIf("manualControlSpeed")] float ManualConveySpeed = 5.0f;
    private Vector2 ConveyDirection;
    void Start()
    {
        if (direction == Direction.LEFT) ConveyDirection = Vector2.left;
        else if (direction == Direction.RIGHT) ConveyDirection = Vector2.right;

        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    void OnCollisionStay2D(Collision2D other)
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + transform.localScale.y), Vector2.right, transform.localScale.x, InteractableLayers);
        if (!hit) return;
        Activated = true;
        other.collider.gameObject.transform.position = new Vector3(other.collider.gameObject.transform.position.x + ConveySpeed * ConveyDirection.x * Time.deltaTime, other.gameObject.transform.position.y, 0);
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + transform.localScale.y), Vector2.right, transform.localScale.x, InteractableLayers);
        if (!hit) return;
        if (other.gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D component))
        {
            component.AddForceX(ConveySpeed * ConveyDirection.x, ForceMode2D.Impulse);
        }
        Activated = false;
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
