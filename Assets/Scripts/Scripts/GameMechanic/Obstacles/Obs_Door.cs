using NaughtyAttributes;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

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
    [SerializeField, ShowIf("newLayersNeeded")] bool ColorInvert = false;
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
        if (!enableConnection) return;
        if (!newLayersNeeded)
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = GameSceneManager.instance.PlayerLayer;
                //play open animation with collider attached
                animator.SetBool("Open", true);
                spriteRenderer.sprite = OpenedDoor;
                foreach(Light2D light in GetComponentsInChildren<Light2D>(true))
                {
                    light.color = new Color(0, 1, 0, 0.25f);
                }


            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = 0;
                animator.SetBool("Open", false);
                spriteRenderer.sprite = ClosedDoor;
                foreach(Light2D light in GetComponentsInChildren<Light2D>(true))
                {
                    light.color = new Color(1,0, 0, 0.25f);
                }

            }
        }
        else
        {
            if (obs_PressurePlate.Activated)
            {
                GetComponent<Collider2D>().excludeLayers = _newActivatedLayers;
                //play open animation with collider attached
                foreach (ParticleSystem particle in GetComponentsInChildren<ParticleSystem>())
                {
                    var main = particle.main;
                    if(!ColorInvert) main.startColor = new Color(0,0f,1f,1);
                    else main.startColor = new Color(1f,0,0f,1);
                }
            }
            else
            {
                GetComponent<Collider2D>().excludeLayers = _newPassableLayers;
                foreach (ParticleSystem particle in GetComponentsInChildren<ParticleSystem>())
                {
                    var pfxMain = particle.main;
                    if(!ColorInvert)pfxMain.startColor = new Color(1f,0,0.0f,1);
                    else  pfxMain.startColor = new Color(0f,0,1f,1);
                }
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
