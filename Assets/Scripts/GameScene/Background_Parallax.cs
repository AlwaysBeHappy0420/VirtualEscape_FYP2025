using UnityEngine;

public class Background_Parallax : MonoBehaviour
{
    private float length, startpos;
    public GameObject cam;
    public float parallaxEffect;
    float dist;
    float temp;

    private void Start()
    {
        startpos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
        
    }

    private void Update()
    {
        dist = cam.transform.position.x * parallaxEffect;
        temp = (cam.transform.position.x * (1 - parallaxEffect));

        transform.position = new Vector3(startpos + dist, cam.transform.position.y, transform.position.z);

        if (temp > startpos + length)
            startpos += length;
        else if (temp < startpos - length)
            startpos -= length;  
    }
}
