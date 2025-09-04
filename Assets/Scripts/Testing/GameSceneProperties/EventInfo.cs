using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EventInfo : MonoBehaviour
{
    public List<GameEvent> EventsList;
    public enum GameEvent
    {
        Limbo = 1,
        Lust,
        Gluttony,
        Greed,
        Wrath,
        Heresy,
        Violence,
        Fraud,
        Treachery
    }
    public void ExecuteEvent(GameEvent gameEvent)
    {

        if (gameEvent == GameEvent.Limbo) LimboEvent();
        else if (gameEvent == GameEvent.Lust) LustEvent();
        else if (gameEvent == GameEvent.Gluttony) GluttonyEvent();
        else if (gameEvent == GameEvent.Greed) GreedEvent();
        else if (gameEvent == GameEvent.Wrath) WrathEvent();
        else if (gameEvent == GameEvent.Heresy) HeresyEvent();
        else if (gameEvent == GameEvent.Violence) ViolenceEvent();
        else if (gameEvent == GameEvent.Fraud) FraudEvent();
        else if (gameEvent == GameEvent.Treachery) TreachEvent();
        else Debug.LogError("No event found");
    }

    private void LimboEvent()
    {
        Debug.Log("Limbo");
    }
    private void LustEvent()
    {
        Debug.Log("Lust");
    }

    private void GluttonyEvent()
    {
        Debug.Log("Gluttony");
    }

    private void GreedEvent()
    {
        Debug.Log("Greed");
    }

    private void WrathEvent()
    {
        Debug.Log("Wrath");
    }

    private void HeresyEvent()
    {
        Debug.Log("Heresy");
    }

    private void ViolenceEvent()
    {
        Debug.Log("Violenct");
    }

    private void FraudEvent()
    {
        Debug.Log("Fraud");
    }

    private void TreachEvent()
    {
        Debug.Log("Treach");
    }
}
