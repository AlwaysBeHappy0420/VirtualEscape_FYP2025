using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(GameSceneManager.instance.stageInfo.CurrentLevelInfo.NextLevelName);
        if(SceneManager.GetActiveScene().name == "Tutorial") return;
    }
}
