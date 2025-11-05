using System.Collections;
using UnityEngine;
[CreateAssetMenu(fileName = "CinematicIn", menuName = "Scriptable Objects/Sequence/CinematicIn")]
public class CinematicEffect : Sequence
{
    Cinematic cinematic;
    public override void Execute()
    {
        finished = false;
        GameObject window = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/Cinematic"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
        cinematic = window.GetComponent<Cinematic>();
        GameSceneManager.instance.StartCoroutine(effect());

    }

    IEnumerator effect()
    {
        while (cinematic.Upper.GetComponent<RectTransform>().position.y >= 1080f)
        {
            cinematic.Upper.transform.position -= new Vector3(0, 2, 0);
            cinematic.Lower.transform.position += new Vector3(0, 2, 0);
            yield return null;
        }
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
