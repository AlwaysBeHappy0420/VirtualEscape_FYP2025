using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public new CinemachineCamera camera;
    private const float DefaultLensSize = 5.0f;
    //These defualt screen size are based on lens size when 10.
    private float XDefaultScreenSize;
    private float YDefaultScreenSize;
    private float SoftZoneSize = 1.5f;
    private List<GameObject> objectsList = new();
    public bool MovingInProgress = false;
    private bool FollowingStatus = false;

    private float ExpandSpeed = 1.5f;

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
    public void SoftUpdateCamPos(List<GameObject> CorpseList, Transform ManualPosition = null)
    {
        if (ManualPosition != null)
        {
            StartCoroutine(MoveCameraSmoothly(new Vector3(ManualPosition.position.x, ManualPosition.position.y, camera.gameObject.transform.position.z)));
            return;
        }
        float[] Xaxis = new float[CorpseList.Count];
        float[] Yaxis = new float[CorpseList.Count];
        int index = 0;

        if(!CheckThereIsCorpse(CorpseList)) return;
        foreach (var obj in CorpseList)
        {
            
            Xaxis[index] = obj.transform.position.x;
            Yaxis[index] = obj.transform.position.y;

            index++;
        }
        float newXpos = (Mathf.Max(Xaxis) + Mathf.Min(Xaxis)) / 2;
        float newYpos = (Mathf.Max(Yaxis) + Mathf.Min(Yaxis)) / 2;

        StartCoroutine(MoveCameraSmoothly(new Vector3(newXpos, newYpos, camera.gameObject.transform.position.z)));

    }

    public void HardUpdateCamPos(List<GameObject> CorpseList, Transform ManualPosition = null)
    {
                if(!CheckThereIsCorpse(CorpseList)) return;
        if (ManualPosition != null)
        {
            camera.gameObject.transform.position = new Vector3(ManualPosition.position.x, ManualPosition.position.y, camera.gameObject.transform.position.z);
            camera.Target.TrackingTarget = CorpseList[0].transform;
            return;
        }
        float[] Xaxis = new float[CorpseList.Count];
        float[] Yaxis = new float[CorpseList.Count];
        int index = 0;


        foreach (var obj in CorpseList)
        {
            Xaxis[index] = obj.transform.position.x;
            Yaxis[index] = obj.transform.position.y;

            index++;
        }
        float newXpos = (Mathf.Max(Xaxis) + Mathf.Min(Xaxis)) / 2;
        float newYpos = (Mathf.Max(Yaxis) + Mathf.Min(Yaxis)) / 2;

        camera.gameObject.transform.position = new Vector3(newXpos, newYpos, camera.gameObject.transform.position.z);
        camera.Target.TrackingTarget = null;

    }

    public void SoftUpdateCamLens(List<GameObject> CorpseList)
    {
        float[] Xaxis = new float[CorpseList.Count];
        float[] Yaxis = new float[CorpseList.Count];
        int index = 0;
                if(!CheckThereIsCorpse(CorpseList)) return;
        foreach (var obj in CorpseList)
        {
            Xaxis[index] = obj.transform.position.x;
            Yaxis[index] = obj.transform.position.y;

            index++;
        }
        float newXpos = (Mathf.Max(Xaxis) + Mathf.Min(Xaxis)) / 2;
        float newYpos = (Mathf.Max(Yaxis) + Mathf.Min(Yaxis)) / 2;

        float FarthestObjXaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Xaxis) - newXpos), Mathf.Abs(Mathf.Min(Xaxis) - newXpos));
        float FarthestObjYaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Yaxis) - newYpos), Mathf.Abs(Mathf.Min(Yaxis) - newYpos));

        if (FarthestObjYaxisLength <= YDefaultScreenSize && FarthestObjXaxisLength <= XDefaultScreenSize)
        {
            StartCoroutine(ExpandCameraSmoothly(DefaultLensSize));
            return;
        }

        if(FollowingStatus)
        {
            StartCoroutine(ExpandCameraSmoothly(DefaultLensSize));
            return;
        }
        float newSize = Mathf.Max(FarthestObjXaxisLength / XDefaultScreenSize, FarthestObjYaxisLength / YDefaultScreenSize);
        if(newSize >= camera.GetComponent<CinemachineConfiner2D>().BoundingShape2D.GetComponent<BoxCollider2D>().size.y - 2.5f)
        {
            newSize = camera.GetComponent<CinemachineConfiner2D>().BoundingShape2D.GetComponent<BoxCollider2D>().size.y - 2.5f;
        }
        if (newSize > 1.0f)
        {
            float newLensSize = newSize * DefaultLensSize;
            StartCoroutine(ExpandCameraSmoothly(newLensSize));
        }
    }    
    
    public void HardUpdateCamLens(List<GameObject> CorpseList)
    {
        float[] Xaxis = new float[CorpseList.Count];
        float[] Yaxis = new float[CorpseList.Count];
        int index = 0;
                if(!CheckThereIsCorpse(CorpseList)) return;
        foreach (var obj in CorpseList)
        {
            Xaxis[index] = obj.transform.position.x;
            Yaxis[index] = obj.transform.position.y;

            index++;
        }
        float newXpos = (Mathf.Max(Xaxis) + Mathf.Min(Xaxis)) / 2;
        float newYpos = (Mathf.Max(Yaxis) + Mathf.Min(Yaxis)) / 2;

        float FarthestObjXaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Xaxis) - newXpos), Mathf.Abs(Mathf.Min(Xaxis) - newXpos));
        float FarthestObjYaxisLength = Mathf.Max(Mathf.Abs(Mathf.Max(Yaxis) - newYpos), Mathf.Abs(Mathf.Min(Yaxis) - newYpos));

        if (FarthestObjYaxisLength <= YDefaultScreenSize && FarthestObjXaxisLength <= XDefaultScreenSize)
        {
            camera.Lens.OrthographicSize = DefaultLensSize;
            return;
        }

        if(FollowingStatus)
        {
            camera.Lens.OrthographicSize = DefaultLensSize;
            return;
        }
        float newSize = Mathf.Max(FarthestObjXaxisLength / XDefaultScreenSize, FarthestObjYaxisLength / YDefaultScreenSize);
        if (newSize > 1.0f)
        {
            float newLensSize = newSize * DefaultLensSize;
            camera.Lens.OrthographicSize = newLensSize;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Following"></param>
    /// <param name="CorpseList"></param>
    /// <param name="Smoothly"></param>
    public void SetCameraFollowStatus(bool Following, List<GameObject> CorpseList, bool Smoothly = false)
    {

        FollowingStatus = Following;
        objectsList = CorpseList;
        if (CorpseList[0] == null)
        {
            Debug.LogError("No target to follow");
            return;
        }

        if (!Smoothly && !MovingInProgress)
        {
            if (Following)
            {
                HardUpdateCamPos(CorpseList, CorpseList[0].transform);
            }
            else
            {
                HardUpdateCamPos(CorpseList);
            }
            HardUpdateCamLens(CorpseList);
            return;
        }

        if (MovingInProgress) return;

        MovingInProgress = true;
        if(Following)
        {
            SoftUpdateCamPos(CorpseList, CorpseList[0].transform);
        }
        else
        {
            camera.Target.TrackingTarget = null;
            SoftUpdateCamPos(CorpseList);
        }
        SoftUpdateCamLens(CorpseList);
    }

    private IEnumerator MoveCameraSmoothly(Vector3 newPos)
    {
        Vector3 startPos = camera.transform.position;
        float elapsedTime = 0f;

        float duration = 1.5f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime * ExpandSpeed;
            float t = elapsedTime / duration;
            if(t >= 1)
            {
                t = 1.0f;
            }
            // Smooth interpolation
            camera.transform.position = Vector3.Lerp(startPos, newPos, t);

            yield return null;
        }

        // Ensure we end exactly at target

        if (!FollowingStatus)
        {
            camera.transform.position = newPos;
            camera.Target.TrackingTarget = null;
        }
        else
        {
            camera.Target.TrackingTarget = objectsList[0].transform;
        }

        MovingInProgress = false;

    }

    private IEnumerator ExpandCameraSmoothly(float newSize)
    {
        float startSize = camera.Lens.OrthographicSize;
        float elapsedTime = 0f;
        float duration = 1.5f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime * ExpandSpeed;
            float t = elapsedTime / duration;

            // Smooth interpolation
            camera.Lens.OrthographicSize = Mathf.Lerp(startSize, newSize, t);

            yield return null;
        }

        camera.Lens.OrthographicSize = newSize;
    }

    public void OutSoftUpdateCamLens(int Size)
    {
        StartCoroutine(ExpandCameraSmoothly(Size));
    }  
}
