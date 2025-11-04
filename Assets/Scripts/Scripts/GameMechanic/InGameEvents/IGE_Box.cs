using System.Collections;
using UnityEngine;

public class IGE_Box : MonoBehaviour
{
    private float lifeTime;
    float timer = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lifeTime = GameObject.FindAnyObjectByType<IGE_CircleBigBoss>().GetTimeOutLimit();
        Destroy(gameObject, lifeTime);
    }

    float a = 1.0f;
    bool reducing = true;
    void Update()
    {
        timer += Time.deltaTime;

        if (timer < lifeTime - 2.0f) return;

        gameObject.GetComponent<SpriteRenderer>().color = new Color(a, a, a, 1);

        if (a <= 0.0f)
        {
            reducing = false;
        }

        if (a >= 1.0f)
        {
            reducing = true;
        }

        if (reducing)
        {
            a -= Time.deltaTime;
        }
        else
        {
            a += Time.deltaTime;
        }
    }
}
