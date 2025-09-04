using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public new CinemachineCamera camera;
    [SerializeField]
    private const float DefaultLensSize = 5.0f;
    //These defualt screen size are based on lens size when 10.
    private float XDefaultScreenSize;
    private float YDefaultScreenSize;
    private float SoftZoneSize = 1.5f;

    private void Awake()
    {
        XDefaultScreenSize = DefaultLensSize * SoftZoneSize * 0.85f;
        YDefaultScreenSize = DefaultLensSize * SoftZoneSize * 0.45f;
        if (camera == null)
        {
            Debug.LogError("Couldnt find a camera in this stage");
        }
    }

    public bool CheckThereIsCorpse(List<GameObject> CorpseList)
    {
        if(CorpseList.Count > 0)
        {
            return true;
        }

        return false;//default is false to make it focus on player
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="CorpseList"></param>
    /// <param name="ManualPosition"> If you need to manually set the camera position to somewhere else like camera start position</param>
    public void UpdateCameraStatus(List<GameObject> CorpseList, Transform ManualPosition = null)
    {
        float[] Xaxis = new float[CorpseList.Count];
        float[] Yaxis = new float[CorpseList.Count];
        int index = 0;


        foreach(var obj in CorpseList)
        {
            Xaxis[index] = obj.transform.position.x;
            Yaxis[index] = obj.transform.position.y;

            index++;
        }
        float newXpos = (Mathf.Max(Xaxis) + Mathf.Min(Xaxis)) / 2;
        float newYpos = (Mathf.Max(Yaxis) + Mathf.Min(Yaxis)) / 2;

        //Set New Pos
        if (ManualPosition == null)
        {
            camera.gameObject.transform.position = new Vector3(newXpos, newYpos, camera.gameObject.transform.position.z);
        }
        else
        {
            camera.gameObject.transform.position = new Vector3(ManualPosition.position.x, ManualPosition.position.y, camera.gameObject.transform.position.z);
        }

        float FarthestObjXaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Xaxis) - newXpos), Mathf.Abs(Mathf.Min(Xaxis) - newXpos));
        float FarthestObjYaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Yaxis) - newYpos), Mathf.Abs(Mathf.Min(Yaxis) - newYpos));

        if(FarthestObjYaxisLength<= YDefaultScreenSize && FarthestObjXaxisLength <= XDefaultScreenSize)
        {
            camera.Lens.OrthographicSize = DefaultLensSize;
            return;
        }

        if(camera.Target.TrackingTarget != null)
        {
            camera.Lens.OrthographicSize = DefaultLensSize;
            return;
        }
        float newSize = Mathf.Max(FarthestObjXaxisLength / XDefaultScreenSize, FarthestObjYaxisLength / YDefaultScreenSize);
        if ( newSize > 1.0f)
        {
            float newLensSize = newSize * DefaultLensSize;
            camera.Lens.OrthographicSize = newLensSize;
        }
    }

    public void SetCameraFollowStatus(bool Following, Transform Target = null)
    {
        if(Following)
        {
            if(Target==null)
            {
                Debug.LogError("No target to follow");
                return;
            }
            camera.Target.TrackingTarget = Target;
            //camera.Follow = Target;
            //camera.LookAt = Target;
            camera.Lens.OrthographicSize = DefaultLensSize;
        }
        else
        {
            camera.Target.TrackingTarget = null;
            //camera.Follow = null;
            //camera.LookAt = null;
        }
    }
}
