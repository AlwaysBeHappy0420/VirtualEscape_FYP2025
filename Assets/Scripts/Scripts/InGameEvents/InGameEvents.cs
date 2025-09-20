using UnityEngine;

public abstract class InGameEvents : MonoBehaviour
{
    [HideInInspector] public string _currentEventName;
    public FunctionSelected func;
    [HideInInspector] public bool _triggered = true;
    protected const string ToggleClosedGroundEventName = "ToggleClosedGround";
    protected const string SpawnCircleBossEventName = "SpawnCircleBoss";
    public enum FunctionSelected
    {
        ToggleOnOffStatus,
        SpawnCircleBoss
    }
}
