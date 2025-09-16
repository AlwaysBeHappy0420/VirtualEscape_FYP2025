using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Scriptable Objects/Dialogue")]
public class Dialogue : ScriptableObject
{
    public List<DialogueBox> dialogueBoxes;

    [System.Serializable]
    public class LeadingWords
    {
        public string word;
        public Dialogue NextDialogue;
        public int ExpectedDialogueBoxIndex;
    }

    [System.Serializable]
    public class DialogueBox
    {
        public string Content;
        public bool PopoutDialogue;
        public Sprite Character;
        public int Place;
        public List<LeadingWords> newLeadingWords;
    }
    
}
