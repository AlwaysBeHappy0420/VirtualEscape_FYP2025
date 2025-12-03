using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;

public class WallCollider : MonoBehaviour
{
    public LayerMask layerMask;
    public LayerMask layer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<BoxCollider2D>().excludeLayers = layerMask;
        StartCoroutine(WaitForGameStart());
    }

    IEnumerator WaitForGameStart()
    {
        yield return new WaitUntil(()=>GameSceneManager.instance.GameStarted);
        GetComponent<BoxCollider2D>().excludeLayers = layer;
    }
}
