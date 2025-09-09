using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Reaper : MonoBehaviour
{
    public static float StartTimer = 300.0f;
    private float DivideUseTimer; //do not change this
    private float speed = 0.1f;
    private GameObject Player;

    private Animator animator;

    [SerializeField]
    private Slider ReaperTime;

    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();
        DivideUseTimer = StartTimer;
    }

    // Update is called once per frame
    void Update()
    {
        ReaperTime.value = StartTimer / DivideUseTimer;

        StartTimer -= Time.deltaTime;
        if (StartTimer > 0.0f)
            return;

        //float Distance = Mathf.Sqrt(Mathf.Pow(Player.transform.position.x - transform.position.x, 2) + Mathf.Pow(Player.transform.position.y - transform.position.y, 2));

        Vector3 Direction = Player.transform.position - transform.position;

        if (Direction.x >= 0)
        {
            animator.SetBool("GoingRight", true);
        }
        else
        {
            animator.SetBool("GoingRight", false);
        }

        Vector3 newDirection = Vector3.RotateTowards(transform.position, Direction, 180, 0);
        transform.position += newDirection * speed * Time.deltaTime;

    }
}
