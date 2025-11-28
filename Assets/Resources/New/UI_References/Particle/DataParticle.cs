using UnityEngine;

public class DataParticle : MonoBehaviour
{
    [SerializeField] Material[] sprites;
    [SerializeField]private Material material;

    void Awake()
    {
        material = GetComponent<ParticleSystemRenderer>().material;
    }

    float timer = 0.0f;
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= 5.0f)
        {
        GetComponent<ParticleSystemRenderer>().material = sprites[Random.Range(0, sprites.Length -1)];
        timer = 0.0f;
        }
    }
}
