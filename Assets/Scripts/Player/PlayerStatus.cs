using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    //This is a script holding player status for the respawn place. 
    public static Vector3 PlayerLastPosition;
    public static int BonusStarCollected = 0;

    private void Start()
    {
        PlayerLastPosition = new Vector3(-15, 6, 0);
    }

    public static void SetPosition(Vector3 LastSavePoint)
    {
        PlayerLastPosition = LastSavePoint;
    }
}
