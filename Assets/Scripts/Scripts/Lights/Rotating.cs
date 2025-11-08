using UnityEditor.Rendering;
using UnityEngine;

public class Rotating : MonoBehaviour
{
    bool goingRight = false;
    [SerializeField] float Angle = 50f;
    [SerializeField]float speed = 1f;
    void Update()
    {
        if (transform.rotation.eulerAngles.z > Angle && transform.rotation.eulerAngles.z < 180.0f)
        {
            goingRight = false;
        }
        else if (transform.rotation.eulerAngles.z > 180.0f && transform.rotation.eulerAngles.z < 360 - Angle)
        {
            goingRight = true;
        }

        if (goingRight)
        {
            transform.Rotate(0, 0, speed * Time.deltaTime);
        }
        else
        {
            transform.Rotate(0, 0, -speed * Time.deltaTime);
        }

    }
}
