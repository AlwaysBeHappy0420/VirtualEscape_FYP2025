using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "CinematicOut", menuName = "Scriptable Objects/Sequence/CinematicOut")]
public class CinematicOut : Sequence
{
    Cinematic cinematic;
    public override void Execute()
    {
        finished = false;
        GameObject window = GameObject.FindGameObjectWithTag("Cinematic");
        if (window == null) Debug.LogError("Null reference");
        cinematic = window.GetComponent<Cinematic>();
                GameSceneManager.instance.StartCoroutine(effect());
    }
    IEnumerator effect()
    {
        while (cinematic.Upper.GetComponent<RectTransform>().position.y <= 1330f)
        {
            cinematic.Upper.transform.position += new Vector3(0, 2, 0);
            cinematic.Lower.transform.position -= new Vector3(0, 2, 0);
            yield return null;
        }
        finished = true;
        Destroy(cinematic.gameObject);
    }

    public override bool Finished()
    {
        return finished;
    }
}
