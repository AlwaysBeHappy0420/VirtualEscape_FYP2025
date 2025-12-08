using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Confirm : MonoBehaviour
{
    [SerializeField] Button Close;
    [SerializeField] Button Yes;
    [SerializeField] Button No;

    private void Start()
    {
        Close.onClick.AddListener(()=> Destroy(this.gameObject));
        Yes.onClick.AddListener(()=> SceneManager.LoadScene("Tutorial"));
        No.onClick.AddListener(()=> SceneManager.LoadScene("Level1Stage1"));

    }

}
