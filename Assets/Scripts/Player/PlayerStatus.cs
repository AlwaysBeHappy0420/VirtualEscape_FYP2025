using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public static Vector3 PlayerLastPosition;
    public static int BonusStarCollected = 0;

    private void Start()
    {
        PlayerLastPosition = new Vector3(-11, 10, 0);
    }

    public static void SetPosition(Vector3 LastSavePoint)
    {
        PlayerLastPosition = LastSavePoint;
    }

    public static void Reset()
    {
        PlayerLastPosition = new Vector3(0, 0, 0);
        BonusStarCollected = 0;
        SceneStatus.CorspeCountInScene = 0;
        SceneStatus.CorspeLimitInScene = 1;
    }
}
