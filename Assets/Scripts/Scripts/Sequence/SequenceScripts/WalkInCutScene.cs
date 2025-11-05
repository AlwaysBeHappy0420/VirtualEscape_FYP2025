using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "WalkInCutscene", menuName = "Scriptable Objects/Sequence/WalkInCutScene")]
public class WalkInCutScene : Sequence
{
    GameObject Player;
    GameObject WalkInDestination;
    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.StartCoroutine(PlayWalkInCutScene());
    }

    IEnumerator PlayWalkInCutScene()
    {
        GameSceneManager.instance.GamePaused = true;
        Player = GameObject.FindGameObjectWithTag("Player");
        WalkInDestination = GameObject.FindGameObjectWithTag("WalkInDestination");
        Player.GetComponentInChildren<Animator>().SetBool("WalkIn", true);
        float distance = WalkInDestination.transform.position.x - Player.transform.position.x;
        while(distance >= 0.1f)
        {
            distance = WalkInDestination.transform.position.x - Player.transform.position.x;
            Player.transform.position += new Vector3(5.0f * Time.deltaTime, 0, 0);
            yield return null;
        }

        Player.GetComponentInChildren<Animator>().SetBool("WalkIn", false);
        yield return new WaitForSeconds(3.0f);
        GameSceneManager.instance.GamePaused = false;
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
