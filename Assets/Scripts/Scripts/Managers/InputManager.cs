using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    private GameObject CurrentShownGameObject;

    public static bool KeyDownEventHappened = false;
    void Update()
    {

        if(Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)) KeyDownEventHappened = true;
        else KeyDownEventHappened = false;


        if (!GameSceneManager.instance.GameStarted) return;

        if(GameSceneManager.instance.GameStarted && !GameSceneManager.instance.GamePaused && GameSaveData.instance.settingsSO.HideCursorWhenInGame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameSceneManager.instance.GamePaused = !GameSceneManager.instance.GamePaused;
            if (GameSceneManager.instance.GamePaused)
            {
                CurrentShownGameObject = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/PauseWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
                return;
            }

            if (CurrentShownGameObject != null)
            {
                Destroy(CurrentShownGameObject);
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerMovementScript.instance.RefreshPlayerSetting();
            GameSceneManager.instance.RefreshSceneSetting();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            PlayerMovementScript.instance.transform.position = SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition;
            foreach (GameObject corpse in GameSceneManager.instance.CorpseList)
            {
                Destroy(corpse);
            }
        }
    }
}
