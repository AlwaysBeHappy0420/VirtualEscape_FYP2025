using System.Collections;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstDeadTrigger", menuName = "Scriptable Objects/TriggerEvents/FirstDeadInStageTrigger")]
public class FirstDeadTrigger : TriggerEvent
{
    public Sequence[] dialogues;
    GameObject Player;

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
        
        Player = GameObject.FindGameObjectWithTag("Player");
        Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        Player.GetComponent<PlayerMovementScript>().enabled = false;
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
        foreach(Sequence dialogue in dialogues)
        {
            dialogue.Execute();
            yield return new WaitUntil(()=> dialogue.Finished());
        }
        Player.GetComponent<PlayerMovementScript>().enabled = false;
        finished = true;
    }

    public override bool Finished()
    {
        return finished;
    }
}
