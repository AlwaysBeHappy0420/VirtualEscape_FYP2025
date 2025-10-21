using UnityEngine;

[CreateAssetMenu(fileName = "Sequence", menuName = "Scriptable Objects/Sequence")]
public abstract class Sequence : ScriptableObject
{
    protected bool finished = false;
    public abstract void Execute();
    public abstract bool Finished();
}
