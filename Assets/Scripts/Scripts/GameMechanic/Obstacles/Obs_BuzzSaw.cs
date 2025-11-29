using UnityEngine;

public class Obs_BuzzSaw : Obstacles
{
    private AudioSource SFXplayer;
    protected override void Start()
    {
        if(SFXplayer == null) 
        {
            SFXplayer = gameObject.AddComponent<AudioSource>();
            SFXplayer.playOnAwake = false;
            SFXplayer.loop = true;
            SFXplayer.clip = Resources.Load<AudioClip>("New/SoundEffects/Finished_Buzzsaw");
            SFXplayer.Play();
        }
    }

    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                PlayerMovementScript.instance.SetPlayerStatus(true);
                Activated = true;
                break;
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                Activated = false;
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
