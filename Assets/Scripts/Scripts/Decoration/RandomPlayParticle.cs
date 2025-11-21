using UnityEngine;

public class RandomPlayParticle : MonoBehaviour
{
    [SerializeField] float timer = 0;
    float min = 5.0f;
    float max = 15.0f;
    void Start()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0,0,Random.Range(0,360f)));
    }
    void Update()
    {
        if(timer <= 0)
        {
            timer = Random.Range(min,max);
            GetComponent<ParticleSystem>().Play();
        }

        if(timer > 0.0f)
        {
            timer -= Time.deltaTime;
        }
    }
}
