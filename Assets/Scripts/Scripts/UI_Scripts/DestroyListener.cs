using UnityEngine;

public class DestroyListener : MonoBehaviour
{
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameEventsManager.StartListening("ResumeGame",ResumeGame);
    }

    void ResumeGame(object o)
    {
        animator.SetBool("Resume", true);
    }
}
