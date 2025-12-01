using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Obs_Collectable : MonoBehaviour
{
    public string Name;
    bool Collected = false;
    void Start()
    {
        Name = SceneManager.GetActiveScene().name;
        foreach(string skull in GameSaveData.CollectedSkull)
        {
            if(Name == skull)
            {
                Collected = true;
                break;
            }
        }

        if(Collected) Destroy(this.gameObject);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == GameSceneManager.instance.PlayerLayerIndex)
        {
            GameSaveData.CollectedSkull.Add(SceneManager.GetActiveScene().name);
        }
        AudioSource SFXplayer = gameObject.AddComponent<AudioSource>();
        SFXplayer.playOnAwake = false;
        GameSaveData.instance.SFXList.Add(SFXplayer);
        GameSaveData.instance.RefreshSFXSourceVolume();
        if(SFXplayer.volume>=0.5f) SFXplayer.volume = 0.5f;
        SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_Collectable"));
        Destroy(this.gameObject, 0.5f);
    }
}
