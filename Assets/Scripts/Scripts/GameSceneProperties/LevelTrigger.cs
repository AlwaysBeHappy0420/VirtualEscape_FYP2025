using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(SceneManager.GetActiveScene().name == "Level3Stage2")
        {
            SceneManager.LoadScene("Credit");
            return;
        }
        SceneManager.LoadScene(GameSceneManager.instance.stageInfo.CurrentLevelInfo.NextLevelName);
        if(SceneManager.GetActiveScene().name == "Tutorial") return;// level progression
    }
}
