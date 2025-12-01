using System;
using UnityEngine;

public class TestKeyBinding : MonoBehaviour
{
    public KeyCode interactKey;
    void Update()
    {
        foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
                interactKey = key;
        }
    }

}
