using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "DialogueReplacable", menuName = "Scriptable Objects/Sequence/DialogueReplacable")]
public class DialogueReplace : Sequence
{
    [Header("Dialogue Setting")]
    public bool OneManShow = false;
    public DialogueSequence[] OptionsDialogue;
    private List<DialogueBox> dialogues;


    GameObject dialogueObject;
    DialogueWindow dialogueWindow;
    private int currentIndex = 0;
    private DialogueBox currentDialogue;
    private GameObject OptionWindow;
    private bool ChangeCharacterTrigger = false;

    public override void Execute()
    {
        finished = false;
        GameSceneManager.instance.GamePaused = true;
        currentIndex = 0;
        if(SceneManager.GetActiveScene().name == "Level1Stage1")
        {
        if(GameSaveData.STEVE_OPENED_UP) dialogues = OptionsDialogue[0].dialogues;
        else if(GameSaveData.STEVE_JOKE) dialogues = OptionsDialogue[1].dialogues;
        else if (GameSaveData.STEVE_GUARD) dialogues = OptionsDialogue[2].dialogues;
        }
        else
        {
            dialogues = OptionsDialogue[GameSaveData.LevelDialogueSelection[SceneManager.GetActiveScene().name]].dialogues;
        }
        
        dialogueObject = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/DialogueWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
        dialogueWindow = dialogueObject.GetComponent<DialogueWindow>();

        currentDialogue = dialogues[currentIndex];

        dialogueWindow.DisplayButton.onClick.AddListener(() => NextDialogue());
        dialogueWindow.SkipButton.onClick.AddListener(() => FinishDialogue());

        if(currentDialogue.Position == 1)
        {
            dialogueWindow.chatAnimator.SetBool("Player",true);
            dialogueWindow.chatAnimator.SetBool("MM",false);
        }
        else
        {
            dialogueWindow.chatAnimator.SetBool("Player",false);
            dialogueWindow.chatAnimator.SetBool("MM",true);
        }

        dialogueWindow.Content.text = currentDialogue.content;

        if (OneManShow)
        {
            dialogueWindow.Pos1.sprite = currentDialogue.sprite;
        }
        else
        {
            switch(currentDialogue.Position)
            {
                case 1:
                    dialogueWindow.Pos1.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos1.sprite = currentDialogue.sprite;
                    dialogueWindow.Pos2.color = new Color(0, 0, 0, 0.5f);
                    break;
                case 2:
                    dialogueWindow.Pos2.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos2.sprite = currentDialogue.sprite;
                    dialogueWindow.Pos1.color = new Color(0, 0, 0, 0.5f);
                    break;
            }
        }
        
        
    }


    public override bool Finished()
    {
        return finished;
    }

    private void NextDialogue()
    {
        if (currentIndex == dialogues.Count)
        {
            FinishDialogue();
            return;
        }
        
        currentDialogue = dialogues[currentIndex];
        
        if(currentDialogue.section == Section.Option)
        {
            OptionWindow = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/Options"),dialogueObject.transform);
            int index = 0;
            foreach(Button button in OptionWindow.GetComponentsInChildren<Button>(true))
            {
                if(button.gameObject.CompareTag("Option"))
                {
                    button.GetComponentInChildren<TMP_Text>().text = currentDialogue.options[index];
                    index++;
                    button.onClick.AddListener(()=>FinishDialogue());
                }
            }
            dialogueWindow.chatAnimator.SetBool("Player",false);
            dialogueWindow.chatAnimator.SetBool("MM",false);
            dialogueWindow.chatAnimator.SetBool("Option",true);
            return;
        }

        if(ChangeCharacterTrigger)
        {
            switch(currentDialogue.Position)
            {
                case 1: 
                dialogueWindow.chatAnimator.SetBool("Player",true);
                dialogueWindow.chatAnimator.SetBool("MM",false);
                break;
                case 2:
                dialogueWindow.chatAnimator.SetBool("Player",false);
                dialogueWindow.chatAnimator.SetBool("MM",true);
                break;

            }
            ChangeCharacterTrigger = false;
        }
        if(currentIndex + 1< dialogues.Count)
        {
            if(dialogues[currentIndex + 1].Position != currentDialogue.Position)
            {
            ChangeCharacterTrigger = true;
            }
        }

        currentIndex++;
        GameSceneManager.instance.StartCoroutine(PresentDialogue());
    }
    private void FinishDialogue()
    {
        if(currentDialogue.section == Section.Option)
        {
            dialogueWindow.chatAnimator.SetBool("Option",false);
            if(OptionWindow!=null)
            {
                OptionWindow.GetComponent<Animator>().SetTrigger("Leave");
            }
            GameSceneManager.instance.StartCoroutine(DelayFinish(1.0f));
            return;
        }
        
        finished = true;
        GameSceneManager.instance.GamePaused = false;
        Destroy(dialogueObject);
    }

    IEnumerator DelayFinish(float waitTime)
    {
        
        yield return new WaitForSeconds(waitTime);
        finished = true;
        GameSceneManager.instance.GamePaused = false;
        Destroy(dialogueObject);
    }
    private IEnumerator PresentDialogue()
    {
        yield return new WaitForSeconds(0.5f);
        dialogueWindow.Content.text = currentDialogue.content;

        if (OneManShow)
        {
            dialogueWindow.Pos1.sprite = currentDialogue.sprite;
        }
        else
        {
            switch(currentDialogue.Position)
            {
                case 1:
                    dialogueWindow.Pos1.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos1.sprite = currentDialogue.sprite;
                    dialogueWindow.Pos2.color = new Color(0, 0, 0, 0.5f);
                    break;
                case 2:
                    dialogueWindow.Pos2.color = new Color(1, 1, 1, 1.0f);
                    dialogueWindow.Pos2.sprite = currentDialogue.sprite;
                    dialogueWindow.Pos1.color = new Color(0, 0, 0, 0.5f);
                    break;
            }
        }
    }
}
