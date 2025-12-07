using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CountDown : MonoBehaviour
{
    public float WaitTime = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitForcountdown());
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    IEnumerator WaitForcountdown()
    {
        yield return new WaitForSeconds(WaitTime);
        SceneManager.LoadScene("MainMenu");
    }
}
