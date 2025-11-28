using System.Collections;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstDeadTrigger", menuName = "Scriptable Objects/TriggerEvents/FirstDeadInStageTrigger")]
public class FirstDeadTrigger : TriggerEvent
{
    [SerializeField] bool ConversationNeeded = false;
    [SerializeField, ShowIf("ConversationNeeded")] Sequence[] dialogues;

    private bool ConversationOnGoing = false;

    public override bool Condition()
    {
        if(GameSceneManager.instance.DeadCount == 1)
        {
            return true;
        }
        return false;
    }

    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.GamePaused = true;
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        if(dialogues != null)
        {
        GameSceneManager.instance.StartCoroutine(Conversation());
        }
        else
        {
            Debug.LogError("No Dialogues Found");
        }
    }

    IEnumerator Conversation()
    {
        ConversationOnGoing = true;
        foreach(Sequence dialogue in dialogues)
        {
            dialogue.Execute();
            yield return new WaitUntil(()=> dialogue.Finished());
        }
        ConversationOnGoing = false;
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
