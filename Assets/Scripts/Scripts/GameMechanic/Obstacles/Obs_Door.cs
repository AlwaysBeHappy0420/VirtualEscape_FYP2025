using NaughtyAttributes;
using UnityEngine;

public class Obs_Door : Obstacles
{
    [SerializeField] Sprite OpenedDoor;
    [SerializeField] Sprite ClosedDoor;
    SpriteRenderer spriteRenderer;
    Animator animator;
    [SerializeField] bool enableConnection = false;
    [SerializeField] bool newLayersNeeded = false;
    [SerializeField, ShowIf("newLayersNeeded")] LayerMask _newActivatedLayers;
    [SerializeField, ShowIf("newLayersNeeded")] LayerMask _newPassableLayers;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    protected override void Start()
    {
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            animator.SetBool("Open", true);
                            spriteRenderer.sprite = OpenedDoor;
        }
        if(Input.GetKeyDown(KeyCode.C))
        {
            animator.SetBool("Open", false);
                            spriteRenderer.sprite = ClosedDoor;
        }
        if (!enableConnection) return;
        if (!newLayersNeeded)
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = GameSceneManager.instance.PlayerLayer;
                //play open animation with collider attached
                animator.SetBool("Open", true);
                spriteRenderer.sprite = OpenedDoor;

            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = 0;
                animator.SetBool("Open", false);
                spriteRenderer.sprite = ClosedDoor;
            }
        }
        else
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = _newActivatedLayers;
                //play open animation with collider attached
            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = _newPassableLayers;
            }
        }
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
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
