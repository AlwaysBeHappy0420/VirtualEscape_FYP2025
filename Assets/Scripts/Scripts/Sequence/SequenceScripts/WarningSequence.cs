using System.Collections;
using System.Dynamic;
using UnityEngine;

[CreateAssetMenu(fileName = "Warning", menuName = "Scriptable Objects/Sequence/Warning")]
public class WarningSequence : Sequence
{
    public override void Execute()
    {
        finished = false;
        GameObject warningLight = Instantiate(Resources.Load<GameObject>("New/Prefabs/Lightings & Particles/WarningLight"));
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
