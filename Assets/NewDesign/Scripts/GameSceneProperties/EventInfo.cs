using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EventInfo : MonoBehaviour
{
    public List<GameEvent> EventsList;
    public enum GameEvent
    {
        EnablePlayerDoubleJump = 1,
        CorpseMovable,
        CorpseInteractable,
        No_Configure
    }
    public void ExecuteEvent(GameEvent gameEvent)
    {
        if (gameEvent == GameEvent.EnablePlayerDoubleJump) EnablePlayerDoubleJumpEvent();
        else if (gameEvent == GameEvent.CorpseInteractable) EnableCorpseInteractEvent();
        else if (gameEvent == GameEvent.CorpseMovable) EnableCorpseMovementEvent();
        else Debug.LogError("No event found");
    }

    private void EnablePlayerDoubleJumpEvent()
    {
        PlayerMovementScript.instance.DoubleJumpEnabled = true;
        PlayerMovementScript.instance.playerStatsReference.jumpTimesCounts = 2;
    }

    private void EnableCorpseMovementEvent()
    {
        GameSceneManager.instance.stageInfo.CorpseMovable= true;
    }

    void EnableCorpseInteractEvent()
    {
        GameSceneManager.instance.stageInfo.CorpseInteractable = true;
    }
}
