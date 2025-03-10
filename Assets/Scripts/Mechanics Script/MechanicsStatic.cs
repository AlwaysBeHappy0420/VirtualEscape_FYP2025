using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField]protected GameObject PlayerPrefab;
    [SerializeField] private GrabbableObject GrabbablePrefab;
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Object"> the object that is collide with the trap</param>
    /// <param name="Xaxis"> the X axis from the collide object</param>
    /// <param name="Yaxis"> the Y axis from the collide object</param>
    /// <param name="Symmetrical"> if the object should have grabbable objects at both top/down or left/right side , default as no</param>
    public void CreateGrabbableObject(GameObject Object, float Xaxis, float Yaxis, bool Symmetrical = false)
    {
        GrabbableObject Obj1, Obj2,Obj3;
        if(Symmetrical)
        {
            Obj1 = Instantiate(GrabbablePrefab, Object.transform.position + new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            Obj2 = Instantiate(GrabbablePrefab, Object.transform.position + new Vector3(-Xaxis, -Yaxis, 0), Quaternion.identity);
            //Obj1.transform.localScale = 
            Obj1.transform.SetParent(Object.transform);
            Obj2.transform.SetParent(Object.transform);
        }
        else
        {

            Obj3 = Instantiate(GrabbablePrefab, new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            Obj3.transform.SetParent(Object.transform);
        }
    }
}
