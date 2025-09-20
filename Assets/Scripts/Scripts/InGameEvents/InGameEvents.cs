using UnityEngine;

public abstract class InGameEvents : MonoBehaviour
{
    public FunctionSelected func;
    protected const string ToggleClosedGroundEventName = "ToggleClosedGround";
    public enum FunctionSelected
    {
        ToggleOnOffStatus
    }
}
