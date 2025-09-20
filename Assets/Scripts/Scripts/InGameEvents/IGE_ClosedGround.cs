using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class IGE_ClosedGround : InGameEvents
{
    [HideInInspector] public string _currentEventName;
    [HideInInspector] public bool enabledToggleEvent = false;

    [SerializeField, ShowIf("enabledToggleEvent")] GameObject _closedGround;

    void OnValidate()
    {
        if (func == FunctionSelected.ToggleOnOffStatus)
        {
            enabledToggleEvent = true;
            _currentEventName = ToggleClosedGroundEventName;
        }
        else enabledToggleEvent = false;
    }

    void Start()
    {
        GameEventsManager.StartListening(ToggleClosedGroundEventName, ToggleOnOff);
    }

    void ToggleOnOff(object o)
    {
            _closedGround.SetActive(!_closedGround.activeSelf);
    }
}
