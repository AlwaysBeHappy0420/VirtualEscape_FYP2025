using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

public class ObjectEvents : UnityEvent<object>{}
public class GameEventsManager : MonoBehaviour
{
    private Dictionary<string, ObjectEvents> eventsDictionary;

    private static GameEventsManager eventsManager;

    public static GameEventsManager instance
    {
        get
        {
            if (!eventsManager)
            {
                eventsManager = FindAnyObjectByType(typeof(GameEventsManager)) as GameEventsManager;

                if (!eventsManager) Debug.LogError("No events Manager Found");
                else eventsManager.Init();
            }
            return eventsManager;
        }
    }

    public void Init()
    {
        if (eventsDictionary == null) eventsDictionary = new();
    }

    public static void StartListening(string eventName, UnityAction<object> listener)
    {
        ObjectEvents thisEvent = null;
        if (instance.eventsDictionary.TryGetValue(eventName, out thisEvent))
        {
            thisEvent.AddListener(listener);
        }
        else
        {
            thisEvent = new ObjectEvents();
            thisEvent.AddListener(listener);
            instance.eventsDictionary.Add(eventName, thisEvent);
        }
    }

    public static void TriggerEvent(string eventName, object parameter = null)
    {
        ObjectEvents objectEvents = null;
        if (instance.eventsDictionary.TryGetValue(eventName, out objectEvents))
        {
            objectEvents.Invoke(parameter);
        }
    }

    public static void StopListening(string eventName, UnityAction<object> listener)
    {
        if (eventsManager == null) { return; }

        ObjectEvents thisEvent = null;

        if (instance.eventsDictionary.TryGetValue(eventName, out thisEvent))
        {
            thisEvent.RemoveListener(listener);
        }
    }
}
