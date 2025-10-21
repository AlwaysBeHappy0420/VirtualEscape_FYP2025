using UnityEngine;

public class IGE_Box : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            Destroy(gameObject, GameObject.FindAnyObjectByType<IGE_CircleBigBoss>().GetTimeOutLimit());
    }
}
