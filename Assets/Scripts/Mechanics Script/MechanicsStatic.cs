using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField]protected GameObject PlayerPrefab;
    [SerializeField] private GrabbableObject GrabbablePrefab;
    private GrabbableObject[] SymmGrabbableObjects;
    private GrabbableObject[] GrabbableObjects;
    public void Die(GameObject Object)
    {
        //dying animation
        Object.GetComponent<Rigidbody2D>().freezeRotation = false;
        Object.GetComponent<PlayerControl>().enabled = false;
        Object.GetComponentInChildren<AudioListener>().enabled = false;
        Object.GetComponentInChildren<UniversalAdditionalCameraData>().enabled = false;
        Object.gameObject.tag = "Corpse";
        Object.gameObject.layer = 7;
        Object.gameObject.name = "Corpse";
        if (SceneStatus.CorspeCountCheck())
        {
            Instantiate(PlayerPrefab, PlayerStatus.PlayerLastPosition, Quaternion.identity);
            SceneStatus.IncreaseCorspeCount();
        }
    }

    public void CreateGrabbableObject(GameObject Object, float Xaxis, float Yaxis, bool Symmetrical = false)
    {
        
        if(Symmetrical)
        {
            SymmGrabbableObjects[0] = Instantiate(GrabbablePrefab, new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            SymmGrabbableObjects[1] = Instantiate(GrabbablePrefab, new Vector3(-Xaxis, -Yaxis, 0), Quaternion.identity);
        }
        else
        {
            for (int GrabbableInObject = GrabbableObjects.Length -1 ; GrabbableInObject < GrabbableObjects.Length; GrabbableInObject++)
            {
                GrabbableObjects[GrabbableInObject] = Instantiate(GrabbablePrefab, new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            }
        }

    }

    public void DeleteGrabbableObject()
    {
        for (int i = 0; i < GrabbableObjects.Length; i++)
            Destroy(GrabbableObjects[i]);
        for (int j = 0; j < SymmGrabbableObjects.Length; j++)
            Destroy(SymmGrabbableObjects[j]);
    }

    public void AdjustGrabbableObjectCenterPointAndSize(int IndexNumber, Vector2 CenterPoint, Vector2 BoxSize, float Radius)
    {
        for (int i =0;i<SymmGrabbableObjects.Length;i++)
        {
            SymmGrabbableObjects[i].BoxSize = BoxSize;
            SymmGrabbableObjects[i].CenterPoint = CenterPoint;
            SymmGrabbableObjects[i].Radius = Radius;
        }
        for(int j = 0; j<GrabbableObjects.Length;j++)
        {
            GrabbableObjects[j].Radius = Radius;
            GrabbableObjects[j].CenterPoint = CenterPoint;
            GrabbableObjects[j].BoxSize = BoxSize;
        }
    }
}
