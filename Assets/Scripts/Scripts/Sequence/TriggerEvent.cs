using UnityEngine;

[CreateAssetMenu(fileName = "WalkInCutscene", menuName = "Scriptable Objects/TriggerEvents")]
public abstract class TriggerEvent : ScriptableObject
{
    public bool _conditionMet = false;
    public bool finished = false;
    public abstract void Execute();
    public abstract bool Condition();

    public abstract bool Finished();
}
