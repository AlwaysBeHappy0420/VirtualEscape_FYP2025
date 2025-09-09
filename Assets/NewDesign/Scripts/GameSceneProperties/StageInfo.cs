using UnityEngine;

public class StageInfo : LevelInfo
{
    public Transform CamStartPos;
    public Transform PlayerStartPos;    
    public bool EventEnabled { get; private set; }

    [Header("Event Booleans")]
    public bool CorpseMovable;
    public bool CorpseInteractable;
    private void Awake()
    {
        EventEnabled = true;

        if (CamStartPos == null)
        {
            Debug.LogError("No Position Assigned");
        }

        if (PlayerStartPos == null)
        {
            Debug.LogError("No Position Assigned");
        }
    }
}
