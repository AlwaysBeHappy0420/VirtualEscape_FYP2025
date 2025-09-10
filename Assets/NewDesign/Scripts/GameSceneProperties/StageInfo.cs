using UnityEngine;

public class StageInfo : LevelInfo
{
    [Header("Stage Infomation")]
    public Transform PlayerStartPos;

    //Events Info
    [HideInInspector] public int CorpseLimit = 1;
    [HideInInspector] public bool enableCorpseTimeLimit = false;
    [HideInInspector] public float CorpseTimeLimit = 0.0f;
    [HideInInspector] public bool CorpseMovable;
    [HideInInspector] public bool CorpseInteractable;


    private void Awake()
    {
        if (PlayerStartPos == null)
        {
            Debug.LogError("No Position Assigned");
        }
    }
}
