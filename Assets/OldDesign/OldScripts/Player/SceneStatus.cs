using UnityEngine;

public class SceneStatus : MonoBehaviour
{
    //this script is mainly to hold whatever will effect the gameplay
    //This is similar to a whole game manager

    public static int AdditionalCorpseCountInScene = 0; // blue corpse
    public static int AdditionalCorpseLimit = 0;

    public static int PlayerOwnedCorpseCountInScene = 0; //red corpse
    public static int PlayerOwnedCorpseLimit = 1;

    public static int PlayerDeadCount = 0;

    public static bool CorspeCountCheck()
    {
        if(PlayerOwnedCorpseCountInScene + AdditionalCorpseCountInScene < AdditionalCorpseLimit + PlayerOwnedCorpseLimit)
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

    public static void IncreaseAdditionalCorspeCount()
    {
        AdditionalCorpseCountInScene++;
    }
    public static void DecreaseAdditionalCorspeCount()
    {
        AdditionalCorpseCountInScene--;
    }
    
    public static int TotalCorpseLimit()
    {
        return AdditionalCorpseLimit + PlayerOwnedCorpseLimit;
    }
}
