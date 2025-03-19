using UnityEngine;

public class SceneStatus : MonoBehaviour
{

    public static int CorpseLimitInScene = 1;
    public static int AdditionalCorpseCountInScene = 0; // blue corpse
    public static int PlayerOwnedCorpseCountInScene = 0; //red corpse

    public static bool CorspeCountCheck()
    {
        if(PlayerOwnedCorpseCountInScene < CorpseLimitInScene)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void IncreasePlayerOwnedCorspeCount()
    {
        PlayerOwnedCorpseCountInScene++;
    }
    public static void DecreasePlayerOwnedCorspeCount()
    {
        PlayerOwnedCorpseCountInScene--;
    }
    public static void IncreaseCorspeLimit()
    {
        CorpseLimitInScene++;
    }
    public static void DecreaseCorspeLimit()
    {
        CorpseLimitInScene++;
    }
}
