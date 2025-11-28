using UnityEngine;

[CreateAssetMenu(fileName = "DialoguePause", menuName = "Scriptable Objects/Sequence/DialoguePause")]
public class DialoguePauseSequence : Sequence
{
    DialoguePause dialoguePause;
    GameObject dialogueWindow;
    public override void Execute()
    {
        finished = false;
        dialogueWindow = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/DialoguePause"),GameObject.FindGameObjectWithTag("MainCanvas").transform);
        dialoguePause = dialogueWindow.GetComponent<DialoguePause>();
        dialoguePause.button.onClick.AddListener(()=>Next());
    }

    private void Next()
    {
        finished = true;
        Destroy(dialogueWindow);
    }

    public override bool Finished()
    {
        return finished;
    }
}
