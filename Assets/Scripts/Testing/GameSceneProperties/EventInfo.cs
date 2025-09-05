using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EventInfo : MonoBehaviour
{
    public List<GameEvent> EventsList;
    public enum GameEvent
    {
        EnablePlayerDoubleJump = 1,
        No_Configure
    }
    public void ExecuteEvent(GameEvent gameEvent)
    {
        if (gameEvent == GameEvent.EnablePlayerDoubleJump) EnablePlayerDoubleJumpEvent();
        else Debug.LogError("No event found");
    }

    private void EnablePlayerDoubleJumpEvent()
    {
        PlayerMovementScript.instance.DoubleJumpEnabled = true;
        PlayerMovementScript.instance.playerStatsReference.jumpTimesCounts = 2;
    }
}
