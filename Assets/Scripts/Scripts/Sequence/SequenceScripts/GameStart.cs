using UnityEngine;

[CreateAssetMenu(fileName = "GameStart", menuName = "Scriptable Objects/Sequence/GameStart")]
public class GameStart : Sequence
{
    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.GameStarted = true;
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
