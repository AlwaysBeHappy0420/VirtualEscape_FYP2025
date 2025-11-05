using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "WalkOutTrigger", menuName = "Scriptable Objects/TriggerEvents/WalkOutTrigger")]
public class WalkOutTrigger : TriggerEvent
{
    GameObject TriggerObject;
    GameObject Player;
    GameObject WalkOutDestination;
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
        GameSceneManager.instance.StartCoroutine(PlayWalkOutCutScene());
    }
    private IEnumerator PlayWalkOutCutScene()
    {
        GameSceneManager.instance.GamePaused = true;
        Player = GameObject.FindGameObjectWithTag("Player");
        Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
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
        finished = true;
        GameSceneManager.instance.GamePaused = false;
    }

    public override bool Finished()
    {
        return finished;
    }
}
