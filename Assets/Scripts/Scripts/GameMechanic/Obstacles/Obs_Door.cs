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

private AudioSource SFXplayer;
    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    protected override void Start()
    {
        if(SFXplayer == null) 
        {
            SFXplayer = gameObject.AddComponent<AudioSource>();
            SFXplayer.playOnAwake = false;
            GameSaveData.instance.SFXList.Add(SFXplayer);
            GameSaveData.instance.RefreshSFXSourceVolume();
            if(SFXplayer.volume >= 0.2f)
            {
                SFXplayer.volume = 0.2f;
            }
        }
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
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_HoloDoorHissing"));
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
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_HoloDoorHissing"));
            }
        }
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.layer == GameSceneManager.instance.PlayerLayerIndex || other.gameObject.layer == GameSceneManager.instance.CorpseLayerIndex)
        SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_HoloDoorChanging"));
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        if(other.gameObject.layer == GameSceneManager.instance.PlayerLayerIndex || other.gameObject.layer == GameSceneManager.instance.CorpseLayerIndex)
        SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_HoloDoorChanging"));
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
