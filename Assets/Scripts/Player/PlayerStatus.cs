using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public static Vector3 PlayerLastPosition;
    public static int BonusStarCollected = 0;

    private void Start()
    {
        PlayerLastPosition = new Vector3(-15, 3, 0);
    }

    public static void SetPosition(Vector3 LastSavePoint)
    {
        PlayerLastPosition = LastSavePoint;
    }

    public static void Reset()
    {
        PlayerLastPosition = new Vector3(0, 0, 0);
        BonusStarCollected = 0;
        SceneStatus.PlayerOwnedCorpseCountInScene = 0;
        SceneStatus.CorpseLimitInScene = 1;
    }
}
