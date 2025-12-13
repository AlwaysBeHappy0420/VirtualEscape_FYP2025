using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        string levelname = SceneManager.GetActiveScene().name;
        
        GameSceneManager.instance.stageInfo.LoadNextLevel();
    }
}
