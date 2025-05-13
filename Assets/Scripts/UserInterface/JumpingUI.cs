using UnityEngine;

public class JumpingUI : MonoBehaviour
{
    float timer = 0;
    float Frequency = 0.5f;
    bool refresh = false;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= Frequency)
        {
            refresh = !refresh;
            if (!refresh)
            {
                transform.localPosition += new Vector3(0, 15f, 0);
            }
            else
            {
                transform.localPosition -= new Vector3(0, 15f, 0);
            }
            timer = 0.0f;
        }
    }
}
