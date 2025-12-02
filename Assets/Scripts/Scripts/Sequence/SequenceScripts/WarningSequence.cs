using System.Collections;
using System.Dynamic;
using UnityEngine;

[CreateAssetMenu(fileName = "Warning", menuName = "Scriptable Objects/Sequence/Warning")]
public class WarningSequence : Sequence
{
    GameObject warningLight;
    AudioSource SFXplayer;
    public override void Execute()
    {
        finished = false;
        warningLight = Instantiate(Resources.Load<GameObject>("New/Prefabs/Lightings & Particles/WarningLight"));
        SFXplayer = warningLight.AddComponent<AudioSource>();
        SFXplayer.playOnAwake = false;
        SFXplayer.loop = true;
        SFXplayer.clip = Resources.Load<AudioClip>("New/SoundEffects/Finished_Siren");
        SFXplayer.Play();
        GameSaveData.instance.SFXList.Add(SFXplayer);
        GameSaveData.instance.RefreshSFXSourceVolume();

        Destroy(warningLight, 5.0f);
        GameSceneManager.instance.StartCoroutine(Done());

    }

    public IEnumerator Done()
    {
        yield return new WaitForSeconds(5.0f);
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
