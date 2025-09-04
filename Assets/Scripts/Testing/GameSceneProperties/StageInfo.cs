using UnityEngine;

public class StageInfo : LevelInfo
{
    public Transform CamStartPos;
    public Transform PlayerStartPos;
    
    public bool EventEnabled { get; private set; }
    private void Awake()
    {
        EventEnabled = true;

        if(CamStartPos == null)
        {
            Debug.LogError("No Position Assigned");
        }

        if(PlayerStartPos == null)
        {
            Debug.LogError("No Position Assigned");
        }
    }
}
