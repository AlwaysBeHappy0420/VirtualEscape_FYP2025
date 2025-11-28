using System.Collections.Generic;
using UnityEngine;

public class GameSaveData : MonoBehaviour
{
    [Header("Conversation Option")]
    public static bool STEVE_OPENED_UP = false;
    public static bool STEVE_JOKE = false;
    public static bool STEVE_GUARD = false;

    public static int GameProgression = 0;

    public static Dictionary<string, int> LevelDialogueSelection = new();


}
