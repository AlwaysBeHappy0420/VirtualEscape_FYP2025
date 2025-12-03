using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "DialogueReplacable", menuName = "Scriptable Objects/Sequence/DialogueReplacable")]
public class DialogueReplace : Sequence
{
    [Header("Dialogue Setting")]
    public bool OneManShow = false;
    public DialogueSequence[] OptionsDialogue;
    public bool UseSaveData_ForL22use = false;
    private List<DialogueBox> dialogues;


    public bool Skippable = true;
    GameObject dialogueObject;
    DialogueWindow dialogueWindow;
    private int currentIndex = 0;
    public DialogueBox currentDialogue;
    private GameObject OptionWindow;
    private bool ChangeCharacterTrigger = false;

    public bool DialoguePresentting = false;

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
        else if (SceneManager.GetActiveScene().name == "Level2Stage1")
        {
            if(GameSaveData.STEVE_OPENED_UP) dialogues = OptionsDialogue[0].dialogues;
            else if(GameSaveData.STEVE_JOKE) dialogues = OptionsDialogue[1].dialogues;
            else if (GameSaveData.STEVE_GUARD) dialogues = OptionsDialogue[2].dialogues;
        }
        else if(SceneManager.GetActiveScene().name == "Level2Stage3")
        {
            if(UseSaveData_ForL22use)
            {
                if(GameSaveData.STEVE_OPENED_UP) dialogues = OptionsDialogue[0].dialogues;
                else if(GameSaveData.STEVE_JOKE) dialogues = OptionsDialogue[1].dialogues;
                else if (GameSaveData.STEVE_GUARD) dialogues = OptionsDialogue[2].dialogues;
            }
            else
            {
                dialogues = OptionsDialogue[GameSaveData.LevelDialogueSelection[SceneManager.GetActiveScene().name]].dialogues;
            }
        }
        else
        {
            dialogues = OptionsDialogue[GameSaveData.LevelDialogueSelection[SceneManager.GetActiveScene().name]].dialogues;
        }
        
        dialogueObject = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/DialogueWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
        dialogueWindow = dialogueObject.GetComponent<DialogueWindow>();
        dialogueWindow.SkipButton.gameObject.SetActive(Skippable);
        currentDialogue = dialogues[currentIndex];
        dialogueWindow.Content.text = "";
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
        if(currentIndex + 1 < dialogues.Count)
        {
            if(dialogues[currentIndex + 1].Position != currentDialogue.Position)
            {
                ChangeCharacterTrigger = true;
            }
        }
        GameSceneManager.instance.StartCoroutine(PresentDialogue());
        
    }


    public override bool Finished()
    {
        return finished;
    }

    public void NextDialogue()
    {
        GameSceneManager.instance.GamePaused = true;
        if(DialoguePresentting) return;
        currentIndex++;
        if (currentIndex >= dialogues.Count)
        {
            FinishDialogue();
            return;
        }
        
        currentDialogue = dialogues[currentIndex];
        if(dialogueWindow != null) dialogueWindow.Content.text = "";
        if(currentDialogue.section == Section.Option)
        {
            OptionWindow = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/Options"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
            int index = 0;
            //Destroy(dialogueObject);
            foreach(Button button in OptionWindow.GetComponentsInChildren<Button>(true))
            {
                if(button.gameObject.CompareTag("Option"))
                {
                    button.GetComponentInChildren<TMP_Text>().text = currentDialogue.options[index];

                    if(index == 0) button.onClick.AddListener(()=> ButterFlyEffectOption(0));
                    else if(index == 1) button.onClick.AddListener(()=> ButterFlyEffectOption(1));
                    else if(index == 2) button.onClick.AddListener(()=> ButterFlyEffectOption(2));
                
                    index++;
                    button.onClick.AddListener(()=>FinishDialogue());

                }
            }
            dialogueWindow.chatAnimator.SetBool("Player",false);
            dialogueWindow.chatAnimator.SetBool("MM",false);
            dialogueWindow.chatAnimator.SetBool("Option",true);
            return;
        }

        if(dialogueObject == null)
        {
            GameSceneManager.instance.StartCoroutine(PresentDialogue());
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

            if(currentIndex + 1 < dialogues.Count)
            {
                if(dialogues[currentIndex + 1].Position != currentDialogue.Position)
                {
                    ChangeCharacterTrigger = true;
                }
            }
        GameSceneManager.instance.StartCoroutine(PresentDialogue());
    }

    private void ButterFlyEffectOption(int option)
    {
        if(SceneManager.GetActiveScene().name == "Level1Stage1")
        {
            switch (option)
            {
                case 0:
                GameSaveData.STEVE_OPENED_UP = true;
                break;
                case 1:
                GameSaveData.STEVE_JOKE = true;
                break;
                case 2:
                GameSaveData.STEVE_GUARD = true;
                break;
            }
        }
        
        if(!GameSaveData.LevelDialogueSelection.ContainsKey(SceneManager.GetActiveScene().name))
        {
            GameSaveData.LevelDialogueSelection.Add(SceneManager.GetActiveScene().name, option);
        }
        else
        {
            GameSaveData.LevelDialogueSelection[SceneManager.GetActiveScene().name] = option;
        }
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
        DialoguePresentting = true;
        yield return new WaitForSeconds(1.0f);
                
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

        //dialogueWindow.Content.text = currentDialogue.content;
        char[] chars = currentDialogue.content.ToCharArray();
        AudioSource SFXplayer = GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<AudioSource>();

        if(SFXplayer == null) SFXplayer = GameObject.FindGameObjectWithTag("MainCanvas").AddComponent<AudioSource>();
        SFXplayer.playOnAwake = false;
        GameSaveData.instance.SFXList.Add(SFXplayer);
        GameSaveData.instance.RefreshSFXSourceVolume();


        float time =  GameSaveData.instance.settingsSO.GameTextSpeedScale/chars.Length;
        for(int i = 0;i<chars.Length;i++)
        {
            dialogueWindow.Content.text += chars[i];
            if(!SFXplayer.isPlaying) SFXplayer.PlayOneShot(Resources.Load<AudioClip>("New/SoundEffects/Finished_Word"));
            yield return new WaitForSeconds(time);
        }
        yield return new WaitForSeconds(1.0f);
        DialoguePresentting = false;
    }
}
