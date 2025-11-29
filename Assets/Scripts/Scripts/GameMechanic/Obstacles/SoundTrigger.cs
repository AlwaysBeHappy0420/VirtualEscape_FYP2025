using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    private AudioSource SFXplayer;
    void Start()
    {
        if(SFXplayer == null) 
        {
            SFXplayer = gameObject.AddComponent<AudioSource>();
            GameSaveData.instance.SFXList.Add(SFXplayer);
            SFXplayer.playOnAwake = false;
            GameSaveData.instance.RefreshSFXSourceVolume();
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.layer == GameSceneManager.instance.PlayerLayerIndex)
        {
            if(!SFXplayer.isPlaying)
            SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_Lightning"));
        }
    }
}
