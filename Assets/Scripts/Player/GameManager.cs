using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //this is a script that is going to be used in every scene, it is not going through every level, but every level has a similar script
    //or Level Blueprint in Unreal

    public static bool GameIsPaused = false;

    //this is a variable to hold player obejct
    private GameObject Player;

    //this is a variable to refresh the searching time
    private float RefreshTime;

    //this is a variable to determine the time gap between each refresh
    private float TimeWanted = 2.0f;

    private GameObject[] CorpseInScene;

    [SerializeField]private GameObject PlayerPrefab;


    // Update is called once per frame
    void Update()
    {
        Debug.Log("Addi" + SceneStatus.AdditionalCorpseCountInScene);
        Debug.Log("Player" + SceneStatus.PlayerOwnedCorpseCountInScene);

        if (!GameIsPaused)
        {
            if (Input.GetKey(KeyCode.Tab) || Input.GetKey(KeyCode.Escape) || Input.GetKey(KeyCode.P))
            {
                GameIsPaused = true;
                Cursor.visible = true;
                //Open Paused Menu
            }
        }
        else
        {
            if(Input.GetKey(KeyCode.Tab) || Input.GetKey(KeyCode.Escape) || Input.GetKey(KeyCode.P))
            {
                GameIsPaused = false;
                Cursor.visible = false;
                //Close Pause Menu
            }
        }

        if (GameIsPaused)
            return;
        else
            Cursor.visible = false;

        RefreshTime -= Time.deltaTime;
        if(RefreshTime <= 2)
        {
            CorpseCollecter();
            RefreshTime = TimeWanted;
            //PlayerDetect(Player);
        }


    }

    //public void PlayerDetect(GameObject Player)
    //{
    //    Player = GameObject.FindGameObjectWithTag("Player");
    //    if (Player == null)
    //    {
    //        Instantiate(PlayerPrefab, PlayerStatus.PlayerLastPosition, Quaternion.identity);
    //        Debug.Log("There is none of the players in scene. Player is auto-generated");
    //    }
    //}

    private void CorpseCollecter()
    {
        //to put all the corpse in scene into an array to make it easier for later actions
        CorpseInScene = GameObject.FindGameObjectsWithTag("Corpse");

        // when the total amount (length of array) of corpse is bigger than the limit of the scene, auto delete the first corpse (first generated)
        if (CorpseInScene.Length > SceneStatus.TotalCorpseLimit())
        {
            //delete the first corpse in the array
            if (SceneStatus.AdditionalCorpseCountInScene >= 1)
            {
                SceneStatus.DecreaseAdditionalCorspeCount();
            }
            else if (SceneStatus.PlayerOwnedCorpseCountInScene >= 1)
            {
                SceneStatus.DecreasePlayerOwnedCorspeCount();
            }
            Destroy(CorpseInScene[0]);

            //since the first is deleted, the second will be come the first, changing the second to the first,
            //until the last (or the limit of the scene) of the array is null, which means is able to have more corpse
            for (int LoopTimes = 0; LoopTimes < SceneStatus.TotalCorpseLimit(); LoopTimes++)
            {
                if (CorpseInScene[SceneStatus.TotalCorpseLimit()] == null)
                    return;
                else
                    CorpseInScene[LoopTimes] = CorpseInScene[LoopTimes + 1];
            }
        }
    }
}
