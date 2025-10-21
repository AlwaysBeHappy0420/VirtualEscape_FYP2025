using System.Collections;
using UnityEditor.Callbacks;
using UnityEngine;

public class IGE_MovingEvent : MonoBehaviour
{
    float value = 5.0f;
    float Margin = 0.1f;
    Rigidbody2D rb;

    GameObject RandomStart;
    GameObject RandomEnd;
    void OnEnable()
    {
        RandomStart = GameObject.FindGameObjectWithTag("RandomStart");
        RandomEnd = GameObject.FindGameObjectWithTag("RandomEnd");
        rb = gameObject.AddComponent<Rigidbody2D>();
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
        rb.gravityScale = 0.0f;
        rb.mass = 1f;
        rb.AddForce(new Vector2(Random.Range(-value, value), Random.Range(-value, value)), ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-value, value));
    }

    float timer = 0.0f;
    void Update()
    {
        if (rb.linearVelocity.x <= Margin && rb.linearVelocityX >= -Margin
        && rb.linearVelocityY <= Margin && rb.linearVelocityY >= -Margin)
        {
            rb.AddForce(new Vector2(Random.Range(-value, value), Random.Range(-value, value)), ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-value, value));
        }

        timer += Time.deltaTime;
        if (timer >= value)
        {
            transform.position = new Vector3(Random.Range(RandomStart.transform.position.x, RandomEnd.transform.position.x), Random.Range(RandomStart.transform.position.y, RandomEnd.transform.position.y), 0);
            timer = 0.0f;
        }
    }

    
}
