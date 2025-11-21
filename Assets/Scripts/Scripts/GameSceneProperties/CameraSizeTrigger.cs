using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraSizeTrigger : MonoBehaviour
{
    public int Size;
    [Range(-5,5)]
    public int XIndex = 0;

    [Range(-5,5)]
    public int YIndex = 0;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.gameObject.CompareTag("Player")) return;
        GameSceneManager.instance.cameraManager.OutSoftUpdateCamLens(Size);
GameSceneManager.instance.cameraManager.camera.GetComponent<CinemachineFollow>().FollowOffset = new Vector3(XIndex, YIndex, -10);
    }
}
