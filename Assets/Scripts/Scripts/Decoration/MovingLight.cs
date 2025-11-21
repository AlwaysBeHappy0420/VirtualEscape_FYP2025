using UnityEngine;

public class MovingLight : MonoBehaviour
{
    public bool Right = true;

    void Start()
    {
        GetComponent<Animator>().SetBool("Right",Right);
    }
}
