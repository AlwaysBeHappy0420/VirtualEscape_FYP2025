using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneLoader : MonoBehaviour
{
    int CurrentIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Current" + CurrentIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(CurrentIndex + 1);
        }
    }
}
