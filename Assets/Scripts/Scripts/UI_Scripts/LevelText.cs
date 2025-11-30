using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelText : MonoBehaviour
{
    void Start()
    {
        string name = SceneManager.GetActiveScene().name;
        switch(name)
        {
            case string n when name == "Level1Stage1":
            GetComponentInChildren<TMP_Text>().text = " Level 1-1";
            break;

                        case string n when name == "Level1Stage2":
            GetComponentInChildren<TMP_Text>().text = " Level 1-2";
            break;

                        case string n when name == "Level1Stage3":
            GetComponentInChildren<TMP_Text>().text = " Level 1-3";
            break;

                        case string n when name == "Level2Stage1":
            GetComponentInChildren<TMP_Text>().text = " Level 2-1";
            break;

                        case string n when name == "Level2Stage2":
            GetComponentInChildren<TMP_Text>().text = " Level 2-2";
            break;

                        case string n when name == "Level2Stage3":
            GetComponentInChildren<TMP_Text>().text = " Level 2-3";
            break;

                        case string n when name == "Level3Stage1":
            GetComponentInChildren<TMP_Text>().text = " Level 3-1";
            break;

                        case string n when name == "Level3Stage2":
            GetComponentInChildren<TMP_Text>().text = " Level 3-2";
            break;
        }
    }
}
