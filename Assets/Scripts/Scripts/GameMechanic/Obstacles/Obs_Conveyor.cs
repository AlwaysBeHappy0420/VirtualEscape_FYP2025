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

    [HideInInspector] public float ConveySpeed;
    [SerializeField] bool multipleObjects = false;
    [SerializeField] bool manualControlSpeed = false;
    [SerializeField] bool enableConnection = false;
    [SerializeField, HideIf("multipleObjects")] bool manualControlObject = false;
    [SerializeField, HideIf("multipleObjects")] bool _objectRotating = false;
    [SerializeField, ShowIf("manualControlSpeed")] float ManualConveySpeed = 5.0f;
    [SerializeField, ShowIf("manualControlObject")] LayerMask newInteractableLayers;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;
    private Vector2 ConveyDirection;
    protected override void Start()
    {
        base.Start();
        if (direction == Direction.LEFT)
        {
            ConveyDirection = Vector2.left;
        }
        else if (direction == Direction.RIGHT)
        {
            ConveyDirection = Vector2.right;
        }
        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;
    }

    public void ChangeConveyorBeltDirection(bool Changed)
    {
        if (Changed)
        {
            if (direction == Direction.LEFT) ConveyDirection = Vector2.right;
            else ConveyDirection = Vector2.left;
        }
        else
        {
            if (direction == Direction.LEFT) ConveyDirection = Vector2.left;
            else ConveyDirection = Vector2.right;
        }

        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;
    }
    void Update()
    {
        if (!enableConnection) return;
        ChangeConveyorBeltDirection(obs_PressurePlate.Activated);

    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (!manualControlObject)
        {
            if (!multipleObjects)
            {
                RaycastHit2D hit = Physics2D.Raycast
                (
                new Vector2(transform.position.x - transform.localScale.x / 2, transform.localScale.y + transform.position.y),
                transform.right,
                transform.localScale.x,
                InteractableLayers
                );

                if (hit)
                {
                    Activated = true;
                    hit.collider.gameObject.transform.position = new
                    Vector3(hit.collider.gameObject.transform.position.x + ConveySpeed * ConveyDirection.x * Time.deltaTime,
                    hit.collider.gameObject.transform.position.y,
                    0);
                }
            }
            else
            {
                if (other.gameObject.layer == GameSceneManager.instance.PlayerLayerIndex || other.gameObject.layer == GameSceneManager.instance.CorpseLayerIndex)
                {
                    other.collider.gameObject.transform.position =
                    new Vector3
                    (
                    other.collider.gameObject.transform.position.x + ConveySpeed * ConveyDirection.x * Time.deltaTime,
                    other.collider.gameObject.transform.position.y,
                    0
                    );
                }
            }
            return;
        }
        RaycastHit2D newUpperHit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2f, transform.position.y + transform.localScale.y),
        transform.right,
        transform.localScale.x,
        newInteractableLayers);
        RaycastHit2D newLowerHit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2f, transform.position.y - transform.localScale.y),
        transform.right,
        transform.localScale.x,
        newInteractableLayers);

        if (newUpperHit)
        {
            GameObject parentObj = newUpperHit.collider.gameObject.GetComponentInParent<Obs_FlameThrowerBase>().gameObject;
            parentObj.transform.position = new
            Vector3(parentObj.transform.position.x + ConveySpeed * ConveyDirection.x * Time.deltaTime,
            parentObj.transform.position.y,
            0);
            if (!_objectRotating) return;
            if (direction == Direction.RIGHT)
            {
                if (newUpperHit.distance >= transform.localScale.x - newUpperHit.collider.gameObject.transform.localScale.x
                    && newUpperHit.distance <= transform.localScale.x)
                {
                    parentObj.transform.localPosition =
                    new Vector3
                    (
                    parentObj.transform.localPosition.x,
                    parentObj.transform.localPosition.y * -1,
                    0
                    );

                    parentObj.transform.localScale =
                    new Vector3
                    (
                        parentObj.transform.localScale.x,
                        parentObj.transform.localScale.y * -1,
                        parentObj.transform.localScale.z
                    );
                    parentObj.GetComponentInChildren<Rigidbody2D>().gravityScale = -1;
                }
            }
            else
            {
                if (newUpperHit.distance <= 0)
                {
                    parentObj.transform.localPosition =
                    new Vector3
                    (
                    parentObj.transform.localPosition.x,
                    parentObj.transform.localPosition.y * -1,
                    0
                    );

                    parentObj.transform.localScale =
                    new Vector3
                    (
                        parentObj.transform.localScale.x,
                        parentObj.transform.localScale.y * -1,
                        parentObj.transform.localScale.z
                    );
                    parentObj.GetComponentInChildren<Rigidbody2D>().gravityScale = -1;
                }
            }
        }
        else if (newLowerHit)
        {
            GameObject parentObj = newLowerHit.collider.gameObject.GetComponentInParent<Obs_FlameThrowerBase>().gameObject;

            parentObj.transform.position =
            new Vector3
            (
                parentObj.transform.position.x - ConveySpeed * ConveyDirection.x * Time.deltaTime,
                parentObj.transform.position.y,
                0
            );

            if (!_objectRotating) return;
            if (direction == Direction.RIGHT)
            {
                if (newLowerHit.distance <= 0)
                {
                    parentObj.transform.localPosition =
                    new Vector3
                    (
                    parentObj.transform.localPosition.x,
                    parentObj.transform.localPosition.y * -1,
                    0
                    );

                    parentObj.transform.localScale =
                    new Vector3
                    (
                        parentObj.transform.localScale.x,
                        parentObj.transform.localScale.y * -1,
                        parentObj.transform.localScale.z
                    );
                    parentObj.GetComponentInChildren<Rigidbody2D>().gravityScale = 1;
                }
            }
            else
            {
                if (newLowerHit.distance >= transform.localScale.x - newLowerHit.collider.gameObject.transform.localScale.x
                && newLowerHit.distance <= transform.localScale.x)
                {
                    parentObj.transform.localPosition =
                    new Vector3
                    (
                    parentObj.transform.localPosition.x,
                    parentObj.transform.localPosition.y * -1,
                    0
                    );

                    parentObj.transform.localScale =
                    new Vector3
                    (
                        parentObj.transform.localScale.x,
                        parentObj.transform.localScale.y * -1,
                        parentObj.transform.localScale.z
                    );
                    parentObj.GetComponentInChildren<Rigidbody2D>().gravityScale = 1;
                }
            }
        }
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

}
