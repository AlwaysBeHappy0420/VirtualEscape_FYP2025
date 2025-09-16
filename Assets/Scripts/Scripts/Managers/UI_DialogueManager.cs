using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UI_DialogueManager : MonoBehaviour
{
    public Dialogue dialogue;
    public GameObject TextwithButton;
    private int length = 0;
    List<string> newText = new();

    private void Start()
    {
        length = dialogue.dialogueBoxes[0].Content.Length;
        if (dialogue.dialogueBoxes[0].newLeadingWords.Count > 0)
        {
            if (dialogue.dialogueBoxes[0].Content.Contains(dialogue.dialogueBoxes[0].newLeadingWords[0].word))
            {
                newText.AddRange(dialogue.dialogueBoxes[0].Content.Split(dialogue.dialogueBoxes[0].newLeadingWords[0].word));
            }
        }
    }
}
