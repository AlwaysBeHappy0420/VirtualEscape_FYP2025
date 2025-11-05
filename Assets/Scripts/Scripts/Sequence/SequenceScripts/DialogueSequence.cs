using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[System.Serializable]
public class DialogueBox
{
    public Sprite sprite;
    [Range(1, 2)]
    public int Position;
    public string name;
    public string content;
}

[CreateAssetMenu(fileName = "Dialogue", menuName = "Scriptable Objects/Sequence/Dialogue")]
public class DialogueSequence : Sequence
{
    GameObject dialogueObject;
    DialogueWindow dialogueWindow;
    public bool OneManShow = false;
    public List<DialogueBox> dialogues;
    private int currentContent = 0;

    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.GamePaused = true;
        currentContent = 0;
        dialogueObject = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/DialogueWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
        dialogueWindow = dialogueObject.GetComponent<DialogueWindow>();

        dialogueWindow.DisplayButton.onClick.AddListener(() => NextDialogue());
        dialogueWindow.SkipButton.onClick.AddListener(() => FinishDialogue());

        PresentDialogue();
    }

    public override bool Finished()
    {
        return finished;
    }

    private void NextDialogue()
    {
        if (currentContent == dialogues.Count - 1)
        {
            FinishDialogue();
            return;
        }
        currentContent++;
        PresentDialogue();
    }
    private void FinishDialogue()
    {
        finished = true;
        GameSceneManager.instance.GamePaused = false;
        Destroy(dialogueObject);
    }

    private void PresentDialogue()
    {
        dialogueWindow.Name.text = dialogues[currentContent].name;
        dialogueWindow.Content.text = dialogues[currentContent].content;
        if (OneManShow)
        {
            dialogueWindow.Pos1.sprite = dialogues[currentContent].sprite;
        }
        else
        {
            switch(dialogues[currentContent].Position)
            {
                case 1:
                    dialogueWindow.Pos1.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos1.sprite = dialogues[currentContent].sprite;
                    dialogueWindow.Pos2.color = new Color(0, 0, 0, 0.5f);
                    break;
                case 2:
                    dialogueWindow.Pos2.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos2.sprite = dialogues[currentContent].sprite;
                    dialogueWindow.Pos1.color = new Color(0, 0, 0, 0.5f);
                    break;
            }
        }
    }
}
