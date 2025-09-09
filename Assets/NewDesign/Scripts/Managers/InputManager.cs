using UnityEngine;

public class InputManager : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKey(KeyCode.R))
        {
            PlayerMovementScript.instance.RefreshPlayerSetting();
            GameSceneManager.instance.RefreshSceneSetting();
            Debug.Log("All settings have been refreshed");
        }
    }
}
