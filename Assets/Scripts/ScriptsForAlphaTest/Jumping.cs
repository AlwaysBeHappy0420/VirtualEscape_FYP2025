using UnityEngine;

public class Jumping : MonoBehaviour
{
    [SerializeField] private float Frequency = 0.5f;
    private float timer = 0.0f;
    private bool refresh = false;
    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= Frequency)
        {
            refresh = !refresh;
            if (!refresh)
            {
                transform.position += new Vector3(0, 0.1f, 0);
            }
            else
            {
                transform.position -= new Vector3(0, 0.1f, 0);
            }
            timer = 0.0f;
        }
    }
}
