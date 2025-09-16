using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            PlayerMovementScript.instance.RefreshPlayerSetting();
            GameSceneManager.instance.RefreshSceneSetting();
            Debug.Log("All settings have been refreshed");
        }
        if (Input.GetKey(KeyCode.Q))
        {
            PlayerMovementScript.instance.transform.position = SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition;
            foreach (GameObject corpse in GameSceneManager.instance.CorpseList)
            {
                Destroy(corpse);
            }
        }
    }
}
