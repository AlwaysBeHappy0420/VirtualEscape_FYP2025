using System;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class EventInfo : MonoBehaviour
{
    public List<GameEvent> EventsList = new();
    public const float absGravity = 9.8f;
    [HideInInspector] public bool enableChangeCorpseLimit = false;
    [HideInInspector] public bool enableCorpseTimeLimit = false;
    [HideInInspector] public bool enableChangeGravityDirection = false;

    [ShowIf("enableChangeCorpseLimit"), SerializeField] private int newCorpseLimit = 1;
    [ShowIf("enableChangeGravityDirection"), SerializeField] private GravityDirection newGravityDirection;
    [ShowIf("enableCorpseTimeLimit"), SerializeField, Tooltip("Minimum is 1 second")] private float corpseTimeLimit = 1;

    private void OnValidate()
    {
        enableChangeCorpseLimit = false;
        enableCorpseTimeLimit = false;
        enableChangeGravityDirection = false;

        foreach (GameEvent gameEvent in EventsList)
        {
            if (gameEvent == GameEvent.ChangeCorpseLimit) enableChangeCorpseLimit = true;
            else if (gameEvent == GameEvent.EnableCorpseTimeLimit) enableCorpseTimeLimit = true;
            else if (gameEvent == GameEvent.ChangeGravityDirection) enableChangeGravityDirection = true;
        }

    }

    public enum GravityDirection
    {
        Upward,
        Left,
        Right,
        NoGravity
    }
    public enum GameEvent
    {
        ChangeCorpseLimit,
        ChangeGravityDirection,
        CorpseInteractable,
        CorpseMovable,
        EnableCorpseTimeLimit,
        EnableDestroyObstaclesEvent_PlaceHolder,
        EnableEffectOnPlayer_PlaceHolder,
        EnablePlayerDoubleJump,
        EnableBlinkingObstacles
    }

    public enum PlayerEffect
    {
        //waiting to be filled
    }
    public void ExecuteEvent(GameEvent gameEvent)
    {
        if (gameEvent == GameEvent.EnablePlayerDoubleJump) EnablePlayerDoubleJumpEvent();
        else if (gameEvent == GameEvent.CorpseInteractable) EnableCorpseInteractEvent();
        else if (gameEvent == GameEvent.CorpseMovable) EnableCorpseMovementEvent();
        else if (gameEvent == GameEvent.ChangeCorpseLimit) ChangeStageCorpseLimit();
        else if (gameEvent == GameEvent.EnableCorpseTimeLimit) EnableCorpseTimeLimit();
        else if (gameEvent == GameEvent.ChangeGravityDirection) EnableChangeGravityDirectionEvent();
    }

    private void EnablePlayerDoubleJumpEvent()
    {
        PlayerMovementScript.instance.DoubleJumpEnabled = true;
        PlayerMovementScript.instance.playerStatsReference.jumpTimesCounts = 2;
    }
    private void EnableCorpseMovementEvent()
    {
        GameSceneManager.instance.stageInfo.CorpseMovable = true;
    }
    void EnableCorpseInteractEvent()
    {
        GameSceneManager.instance.stageInfo.CorpseInteractable = true;
    }
    void ChangeStageCorpseLimit()
    {
        GameSceneManager.instance.stageInfo.CorpseLimit = newCorpseLimit;
    }
    void EnableCorpseTimeLimit()
    {
        GameSceneManager.instance.stageInfo.enableCorpseTimeLimit = true;
        GameSceneManager.instance.stageInfo.CorpseTimeLimit = corpseTimeLimit;
    }

    void EnableChangeGravityDirectionEvent()
    {
        if (newGravityDirection == GravityDirection.Upward) Physics2D.gravity = Vector2.up * absGravity;
        else if (newGravityDirection == GravityDirection.Left) Physics2D.gravity = Vector2.left * absGravity;
        else if (newGravityDirection == GravityDirection.Right) Physics2D.gravity = Vector2.right * absGravity;
        else if (newGravityDirection == GravityDirection.NoGravity) Physics2D.gravity = Vector2.zero;


    }


}