using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class Obs_CheckPoint : Obstacles
{
    [SerializeField] Sprite ClosedSprite;
    [SerializeField] Sprite OpenedSprite;

    Animator animator;
    SpriteRenderer spriteRenderer;
    AudioSource SFXplayer;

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
        }
    }

    private void Update()
    {
        if(SFXplayer.volume >= 0.8f) SFXplayer.volume = 0.8f;
        if (SaveSystem.GetData(SceneManager.GetActiveScene().name) == null) return;
        if(SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition != transform.position)
        {
            animator.SetBool("Work", false);
            spriteRenderer.sprite = ClosedSprite;
            Activated = false;
            GetComponentInChildren<Light2D>().enabled = false;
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
        if(!Activated)
        {
            if(!SFXplayer.isPlaying)
            SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_CheckPoint"));
        }
        switch (other.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                SaveSystem.Save(SceneManager.GetActiveScene().name, this.gameObject);
                TriggerInGameEvent();
                animator.SetBool("Work",true);
                spriteRenderer.sprite = OpenedSprite;
                Activated = true;
                GetComponentInChildren<Light2D>().enabled = true;
                break;
        }
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
