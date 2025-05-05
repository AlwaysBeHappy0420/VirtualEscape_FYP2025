using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Reaper : MonoBehaviour
{
    [SerializeField]
    Image TimeImage;
    public static float StartTimer = 10.0f;
    private float DivideUseTimer; //do not change this
    private float speed = 0.1f;
    private GameObject Player;

    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        DivideUseTimer = StartTimer;
    }

    // Update is called once per frame
    void Update()
    {
        TimeImage.fillAmount = StartTimer / DivideUseTimer;

        StartTimer -= Time.deltaTime;
        if (StartTimer > 0.0f )
            return;

        //float Distance = Mathf.Sqrt(Mathf.Pow(Player.transform.position.x - transform.position.x, 2) + Mathf.Pow(Player.transform.position.y - transform.position.y, 2));

        Vector3 Direction = Player.transform.position - transform.position;
        Vector3 newDirection = Vector3.RotateTowards(transform.position, Direction, 180, 0);
        transform.position += newDirection * speed * Time.deltaTime;

    }
}
