using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //this is a variable to hold player obejct
    private GameObject Player;

    //this is a variable to refresh the searching time
    private float RefreshTime;

    private float TimeWanted = 2.0f;

    // Update is called once per frame
    void Update()
    {
        RefreshTime -= Time.deltaTime;
        if(RefreshTime <=0)
        {
            RefreshTime = TimeWanted;
            Player = GameObject.FindGameObjectWithTag("Player");
            if(Player == null)
            {
                Debug.Log("There is none of the players. Please restart the game.");
            }
        }

        if(Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(0);
        }
    }
}
