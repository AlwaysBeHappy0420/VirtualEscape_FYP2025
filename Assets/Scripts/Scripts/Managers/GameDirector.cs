using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public static GameDirector instance;
    public List<Sequence> Sequences;
    public List<TriggerEvent> Triggers;

    private TriggerEvent triggerEvent;
    private bool triggerOnGoing = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        StartCoroutine(ExecuteSequence());
    }

    void Update()
    {
        if (triggerOnGoing) return;
        foreach (TriggerEvent trigger in Triggers)
        {
            if (!trigger.Condition()) continue;
            triggerEvent = trigger;
            break;
        }
        if(triggerEvent != null) StartCoroutine(ExecuteTrigger());
    }

    public IEnumerator ExecuteTrigger()
    {
        triggerOnGoing = true;
        if (Triggers.Contains(triggerEvent)) Triggers.Remove(triggerEvent);
        triggerEvent.Execute();
        yield return new WaitUntil(() => triggerEvent.Finished());
        triggerEvent = null;
        triggerOnGoing = false;
    }

    private IEnumerator ExecuteSequence()
    {
        foreach(Sequence sequence in Sequences)
        {
            sequence.Execute();

            yield return new WaitUntil(() => sequence.Finished());
        }
    }
}
