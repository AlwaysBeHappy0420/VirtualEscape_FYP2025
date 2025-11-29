using System.Collections;
using UnityEditor.SearchService;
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

    IEnumerator WaitForcountdown()
    {
        yield return new WaitForSeconds(WaitTime);
        SceneManager.LoadScene("MainMenu");
    }
}
