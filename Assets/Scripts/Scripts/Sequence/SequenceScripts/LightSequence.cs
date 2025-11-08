using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
[CreateAssetMenu(fileName = "LightSequence", menuName = "Scriptable Objects/Sequence/LightSequence")]
public class LightSequence : Sequence
{
    List<GameObject> Light;
    GameObject LightToOpen;
    public override void Execute()
    {
        Light = new();
        finished = false;
        LightToOpen = GameObject.FindGameObjectWithTag("SequenceTarget");
        GameSceneManager.instance.StartCoroutine(Sequence());

    }
    
    IEnumerator Sequence()
    {
        GameObject obj = GameObject.FindGameObjectWithTag("SequenceActor");
        yield return new WaitForSeconds(3.0f);
        obj.SetActive(false);

        obj = GameObject.FindGameObjectWithTag("SequenceSecondActor");
        obj.GetComponent<Animator>().SetBool("Work", true);
        yield return null;
        yield return new WaitForSeconds(3.0f);
        obj.SetActive(false);
        yield return new WaitForSeconds(1.0f);
        
        LightToOpen.GetComponent<Light2D>().intensity = 1.0f;

        for (int i = 0; i < Light.Count; i++)
        {
            Destroy(Light[i]);
        }
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
