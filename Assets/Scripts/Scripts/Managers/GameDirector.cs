using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public static GameDirector instance;
    public List<Sequence> Sequences;
    public List<TriggerEvent> Triggers;

    private TriggerEvent triggerEvent;
    private bool triggerOnGoing = false;

    Sequence currentSequence;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        StartCoroutine(ExecuteSequence());
    }

    void Update()
    {
        if(currentSequence!= null)
        { 
            if(!InputManager.KeyDownEventHappened)return;
            
            switch(currentSequence)
            {
                case DialogueSequence DialogueSeq when currentSequence is DialogueSequence:
                    DialogueSeq = (DialogueSequence)currentSequence;
                    DialogueSeq.NextDialogue();
                    break;
                case DialogueReplace DialogueRep when currentSequence is DialogueReplace:
                    DialogueRep = (DialogueReplace)currentSequence;
                    DialogueRep.NextDialogue();
                    break;
            }
            
        }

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
            currentSequence = sequence;
            sequence.Execute();


            yield return new WaitUntil(() => sequence.Finished());
            currentSequence = null;
        }
    }
}
