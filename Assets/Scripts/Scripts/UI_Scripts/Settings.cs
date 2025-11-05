using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] Button BackButton;

    void OnEnable()
    {
        BackButton.onClick.AddListener(() => Destroy(this.gameObject, 1.0f));
    }
}
