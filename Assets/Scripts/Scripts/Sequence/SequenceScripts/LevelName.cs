using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelName", menuName = "Scriptable Objects/Sequence/LevelName")]
public class LevelName : Sequence
{
    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.StartCoroutine(effect());
    }

    IEnumerator effect()
    {
        GameObject obj = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/LevelTextPanel"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
        yield return new WaitForSeconds(2.0f);
        Destroy(obj);
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
