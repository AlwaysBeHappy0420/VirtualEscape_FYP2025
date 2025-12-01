using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using NaughtyAttributes.Test;
using Unity.Collections;
using UnityEngine;

public class Obs_Conveyor : Obstacles
{
    public enum Direction
    {
        LEFT,
        RIGHT,
        FakeRight,
        FakeLeft
    }

    private enum func
    {
        RevertBeltDirection,
        ActivateBelt
    }

    public bool Working = true;
    public int BeltLength = 1;
    private Animator animator;

    [SerializeField] GameObject RightHead;
    [SerializeField] GameObject Content;
    public Direction direction;
    [HideInInspector] public float ConveySpeed = 0.0f;
    [SerializeField] bool manualControlSpeed = false;
    [SerializeField] bool enableConnection = false;
    [SerializeField, ShowIf("manualControlSpeed")] float ManualConveySpeed = 5.0f;
    [SerializeField, ShowIf("enableConnection")] Obs_PressurePlate obs_PressurePlate;
    [SerializeField,ShowIf("enableConnection")] func Purpose = func.RevertBeltDirection;
    
    private Vector2 ConveyDirection;

    private AudioSource SFXplayer;

    void OnValidate()
    {
        RightHead.transform.localPosition = new Vector3(BeltLength + 1, 0, 0);
    }
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    protected override void Start()
    {
        base.Start();
        for (int i = 1; i <= BeltLength; i++)
        {
            GameObject belt = Instantiate(Resources.Load<GameObject>("New/Prefabs/Obstacles/BeltBody"), Content.transform);
            belt.transform.localPosition = new Vector3(i, 0, 0);
        }

                
        if(SFXplayer == null) 
        {
            SFXplayer = gameObject.AddComponent<AudioSource>();
            GameSaveData.instance.SFXList.Add(SFXplayer);
            SFXplayer.playOnAwake = false;
            SFXplayer.loop = true;
            SFXplayer.clip = Resources.Load<AudioClip>("New/SoundEffects/Finished_Conveyor");
            SFXplayer.Play();
            GameSaveData.instance.RefreshSFXSourceVolume();
        }
        StartCoroutine(WaitForStart());

    }
    
    IEnumerator WaitForStart()
    {
        Working = false;
        yield return new WaitUntil(() => GameSceneManager.instance.GameStarted);
        Working = true;
        if (direction == Direction.LEFT)
        {
            ConveyDirection = Vector2.left;
            animator.SetBool("Forward", true);
            animator.SetBool("Backward", false);
        }
        else if (direction == Direction.RIGHT)
        {
            ConveyDirection = Vector2.right;
            animator.SetBool("Backward", true);
            animator.SetBool("Forward", false);
        }
        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;

    }

    public void ChangeConveyorBeltDirection(bool Changed)
    {
        if (Changed)
        {
            if (direction == Direction.LEFT)  
            {
                ConveyDirection = Vector2.right;
                direction = Direction.FakeRight;
            }
            else if(direction == Direction.RIGHT)
            {
                ConveyDirection = Vector2.left;
                direction = Direction.FakeLeft;
            }
        }
        else
        {
            if (direction == Direction.LEFT || direction == Direction.FakeRight) 
            {
                ConveyDirection = Vector2.left;
                direction = Direction.LEFT;
            }
            else if (direction == Direction.RIGHT|| direction == Direction.FakeLeft )
            {
                ConveyDirection = Vector2.right;
                direction = Direction.RIGHT;
            }
        }
        if(direction == Direction.LEFT || direction == Direction.FakeLeft)
        {
            animator.SetBool("Forward", true);
            animator.SetBool("Backward", false);
        }
        else
        {
            animator.SetBool("Backward", true);
            animator.SetBool("Forward", false);
        }
        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;
    }
    void Update()
    {
        SFXplayer.volume = Mathf.Min(SFXplayer.volume, 0.05f);
        if (!enableConnection) return;
        if (obs_PressurePlate == null)
        {
            Debug.LogError("No PressurePlate Attached");
            return;
        }

            if (Purpose == func.RevertBeltDirection) ChangeConveyorBeltDirection(obs_PressurePlate.Activated);
            else if (Purpose == func.ActivateBelt) ActivateBelt(obs_PressurePlate.Activated);
    }
    
    public void ActivateBelt(bool Activated)
    {
        if (!Activated)
        {
            Working = false;
            ConveySpeed = 0;
            animator.SetBool("Forward", false);
            animator.SetBool("Backward", false);
            return;
        }

        Working = true;
        if (!manualControlSpeed) ConveySpeed = PlayerMovementScript.instance.playerStatsReference.moveSpeed + 1.0f;
        else ConveySpeed = ManualConveySpeed;
        
        if (direction == Direction.LEFT)
        {
            animator.SetBool("Forward", true);
            animator.SetBool("Backward", false);
        }
        else if (direction == Direction.RIGHT)
        {
            animator.SetBool("Backward", true);
            animator.SetBool("Forward", false);
        }
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    void OnCollisionStay2D(Collision2D other)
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
