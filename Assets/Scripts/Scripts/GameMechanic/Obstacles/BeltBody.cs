using UnityEngine;

public class BeltBody : MonoBehaviour
{
    Obs_Conveyor parent;
    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        parent = GetComponentInParent<Obs_Conveyor>();
    }

    void Update()
    {
        if (!parent.Working)
        {
            animator.SetBool("Backward", false);
            animator.SetBool("Forward", false);
            return;
        }
        if (parent.direction == Obs_Conveyor.Direction.LEFT || parent.direction == Obs_Conveyor.Direction.FakeLeft)
        {
            animator.SetBool("Forward", true);
            animator.SetBool("Backward", false);
        }
        else
        {
            animator.SetBool("Backward", true);
            animator.SetBool("Forward", false);
        }
    }
}
