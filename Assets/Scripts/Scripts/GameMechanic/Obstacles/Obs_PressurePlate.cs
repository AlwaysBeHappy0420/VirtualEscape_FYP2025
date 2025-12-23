using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class Obs_PressurePlate : Obstacles
{
    public bool _inverse = false;
    public bool SwitchingUse = false;
    public bool DontActivatebyOther = false;
    private bool once = false;

    [SerializeField] Sprite ActivatedSprite;
    [SerializeField] Sprite Normal;
    [SerializeField] GameObject Camera;
    private float cameraTime = 5.0f;

    private AudioSource SFXplayer;
    protected override void Start()
    {
        Activated = _inverse;
        if(SFXplayer == null) 
        {
            SFXplayer = gameObject.AddComponent<AudioSource>();
            GameSaveData.instance.SFXList.Add(SFXplayer);
            SFXplayer.playOnAwake = false;
            GameSaveData.instance.RefreshSFXSourceVolume();
        }
    }

    void Update()
    {
        if (Activated) GetComponent<SpriteRenderer>().sprite = ActivatedSprite;
        else GetComponent<SpriteRenderer>().sprite = Normal;
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("BigBoss")) 
        {
            if(!DontActivatebyOther) Activated = !_inverse;
            return;
        }
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = !_inverse;
                TriggerInGameEvent();
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_PressurePlate"));
                if(Camera!= null && !once) StartCoroutine(ChangeCameraView());
                if(SwitchingUse) SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_Switching"));
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = !_inverse;
                TriggerInGameEvent();
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_PressurePlate"));
                break;
        }

        
    }

    IEnumerator ChangeCameraView()
    {
        GameSceneManager.instance.GamePaused = true;
        GameSceneManager.instance.GameInstantStop = true;
        Camera.SetActive(true);
        once = true;

        yield return new WaitForSeconds(cameraTime);

        Camera.SetActive(false);
        yield return new WaitForSeconds(2.0f);
        GameSceneManager.instance.GamePaused = false;
                GameSceneManager.instance.GameInstantStop = false;
        
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("BigBoss")) 
        {
            if(!DontActivatebyOther)Activated = !_inverse;
            return;
        }
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = !_inverse;
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = !_inverse;
                break;
        }
        

    }

    protected override void OnCollisionExit2D(Collision2D other)
    {

        if(other.gameObject.CompareTag("BigBoss")) 
        {
            if(!DontActivatebyOther)Activated = !_inverse;
            return;
        }
        switch (other.collider.gameObject.layer)
        {
            case int n when n == GameSceneManager.instance.PlayerLayerIndex:
                Activated = _inverse;
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_PressurePlate"));
                break;
            case int n when n == GameSceneManager.instance.CorpseLayerIndex:
                Activated = _inverse;
                if(SFXplayer.isPlaying) return;
                SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_PressurePlate"));
                break;
        }

    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
