using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] Button BackButton;
    Animator animator;
    void OnEnable()
    {
        animator = GetComponent<Animator>();
        BackButton.onClick.AddListener(() => Close());
    }

    void Close()
    {
        animator.SetTrigger("Close");
        Destroy(this.gameObject, 1.0f);
    }
}
