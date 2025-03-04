using UnityEngine;

public class SceneStatus : MonoBehaviour
{
    public static int CorspeLimitInScene = 1;
    public static int CorspeCountInScene = 0;

    public static bool CorspeCountCheck()
    {
        if(CorspeCountInScene < CorspeLimitInScene)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void IncreaseCorspeCount()
    {
        CorspeCountInScene++;
    }
    public static void DecreaseCorspeCount()
    {
        CorspeCountInScene--;
    }
    public static void IncreaseCorspeLimit()
    {
        CorspeLimitInScene++;
    }
    public static void DecreaseCorspeLimit()
    {
        CorspeLimitInScene++;
    }
}
