using System.Collections;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "WalkOutTrigger", menuName = "Scriptable Objects/TriggerEvents/WalkOutTrigger")]
public class WalkOutTrigger : TriggerEvent
{
    [SerializeField] bool ConversationNeeded = false;
    [ShowIf("ConversationNeeded")] public Sequence[] dialogues;
    GameObject TriggerObject;
    GameObject Player;
    GameObject WalkOutDestination;

    private bool ConversationOnGoing = false;
    public override bool Condition()
    {
        TriggerObject = GameObject.FindGameObjectWithTag("TriggerObject");
        if (!TriggerObject.activeInHierarchy) return false;

        if (TriggerObject.TryGetComponent<Obs_CheckPoint>(out Obs_CheckPoint component))
        {
            _conditionMet = component.Activated;
        }
        return _conditionMet;
    }

    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.GamePaused = true;
        Player = GameObject.FindGameObjectWithTag("Player");
        Player.GetComponent<PlayerMovementScript>().enabled = false;
        Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        if(ConversationNeeded)
        {
            if(dialogues == null) Debug.LogError("No Dialogue Found");
            GameSceneManager.instance.StartCoroutine(Conversation());
        }
        GameSceneManager.instance.StartCoroutine(PlayWalkOutCutScene());

        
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
    }
    private IEnumerator PlayWalkOutCutScene()
    {
        yield return new WaitUntil(()=> ConversationOnGoing == false);

        Player = GameObject.FindGameObjectWithTag("Player");
        yield return new WaitForSeconds(3.0f);

        WalkOutDestination = GameObject.FindGameObjectWithTag("WalkOutDestination");
        Player.GetComponentInChildren<Animator>().SetBool("WalkIn", true);
        float distance = WalkOutDestination.transform.position.x - Player.transform.position.x;
        while (distance >= 0.1f)
        {
            distance = WalkOutDestination.transform.position.x - Player.transform.position.x;
            Player.transform.position += new Vector3(3.0f * Time.deltaTime, 0, 0);
            yield return null;
        }

        Player.GetComponentInChildren<Animator>().SetBool("WalkIn", false);
         Player.GetComponent<PlayerMovementScript>().enabled = true;
        finished = true;
        GameSceneManager.instance.GamePaused = false;
    }

    public override bool Finished()
    {
        return finished;
    }
}
