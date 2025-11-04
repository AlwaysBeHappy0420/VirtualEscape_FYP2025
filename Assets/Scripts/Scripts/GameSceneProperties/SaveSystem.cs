using System.Collections.Generic;
using UnityEngine;

public static class SaveSystem
{
    public class SaveData
    {
        public Vector3 SavedPosition;
    }
    public static Dictionary<string, SaveData> savedDataDictionary = new();

    public static void Save(string SaveKey, GameObject o)
    {
        if (savedDataDictionary.ContainsKey(SaveKey))
        {
            savedDataDictionary[SaveKey].SavedPosition = o.transform.position;
        }
        else
        {
            SaveData saveData = new()
            {
                SavedPosition = o.transform.position
            };

            savedDataDictionary.Add(SaveKey, saveData);
        }
    }

    public static SaveData GetData(string SaveKey)
    {
        if(savedDataDictionary[SaveKey] != null)
        {
            return savedDataDictionary[SaveKey];
        }
        return null;
    }

}
