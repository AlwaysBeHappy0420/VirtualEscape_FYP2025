using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    private GameObject CurrentShownGameObject;
    public static bool KeyDownEventHappened = false;
    float HoldTime = 0.0f;
    private bool holding = false;
    void Update()
    {

        if(Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)) KeyDownEventHappened = true;
        else KeyDownEventHappened = false;
        if(GameDirector.instance.currentSequence != null) 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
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

        if (!GameSceneManager.instance.GameStarted) return;


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameSceneManager.instance.GamePaused = !GameSceneManager.instance.GamePaused;
            if (GameSceneManager.instance.GamePaused && CurrentShownGameObject == null)
            {
                CurrentShownGameObject = Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/PauseWindow"), GameObject.FindGameObjectWithTag("MainCanvas").transform);
                return;
            }

            if (CurrentShownGameObject != null)
            {
                Destroy(CurrentShownGameObject);
                CurrentShownGameObject = null;
            }
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
                    string levelname = SceneManager.GetActiveScene().name;
        switch(levelname)
        {
            case string n when levelname == "Tutorial":
            GameSaveData.GameProgression = 0;
            break;
            
            case string n when levelname == "Level1Stage1":
            GameSaveData.GameProgression = 1;
            break;

            case string n when levelname == "Level1Stage2":
            GameSaveData.GameProgression = 2;
            break;

            case string n when levelname == "Level1Stage3":
            GameSaveData.GameProgression = 3;
            break;

            case string n when levelname == "Level2Stage1":
            GameSaveData.GameProgression = 4;
            break;

            case string n when levelname == "Level2Stage2":
            GameSaveData.GameProgression = 5;
            break;

            case string n when levelname == "Level2Stage3":
            GameSaveData.GameProgression = 6;
            break;

            case string n when levelname == "Level3Stage1":
            GameSaveData.GameProgression = 7;
            break;

            case string n when levelname == "Level3Stage2":
            GameSaveData.GameProgression = 8;
            break;
        }
            GameSceneManager.instance.stageInfo.LoadNextLevel();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            holding = true;
            PlayerMovementScript.instance.RefreshPlayerSetting();
            GameSceneManager.instance.RefreshSceneSetting();
        }
        else if (Input.GetKeyUp(KeyCode.R))
        {
            holding = false;
        }


        if(holding)
        {
            HoldTime+= Time.deltaTime;
            if(HoldTime >= 1.5f) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else HoldTime = 0.0f;
        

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
