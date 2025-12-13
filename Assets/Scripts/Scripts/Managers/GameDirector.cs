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

    public Sequence currentSequence;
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
                    if(DialogueSeq.DialoguePresentting) break;
                    if(DialogueSeq.currentDialogue.section == Section.Option) break;
                    DialogueSeq.NextDialogue();
                    break;
                case DialogueReplace DialogueRep when currentSequence is DialogueReplace:
                    DialogueRep = (DialogueReplace)currentSequence;
                    if(DialogueRep.DialoguePresentting) break;
                    if(DialogueRep.currentDialogue.section == Section.Option) break;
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
        while(!triggerEvent.Finished())
        {
            switch(triggerEvent)
            {
                case TriggerEvent triggerEvents when triggerEvent is FirstDeadTrigger:
                    foreach(Sequence sequence in (triggerEvent as FirstDeadTrigger).dialogues)
                    {
                        if(sequence is not DialogueSequence && sequence is not DialogueReplace) continue;
                
                        if(!sequence.Finished()) currentSequence = sequence;
                        yield return new WaitUntil(()=>sequence.Finished());
                    }
                    break;
                case TriggerEvent trigger when triggerEvent is WalkOutTrigger:
                    foreach(Sequence sequence in (triggerEvent as WalkOutTrigger).dialogues)
                    {
                        if(sequence is not DialogueSequence && sequence is not DialogueReplace) continue;
                
                        if(!sequence.Finished()) currentSequence = sequence;
                        yield return new WaitUntil(()=>sequence.Finished());
                    }
                    break;
            }
            
            yield return null;
        }
        currentSequence = null;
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