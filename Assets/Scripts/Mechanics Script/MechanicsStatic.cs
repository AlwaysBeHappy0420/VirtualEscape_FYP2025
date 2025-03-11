using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField]protected GameObject PlayerPrefab;
    [SerializeField] private GrabbableObject GrabbablePrefab;
    private Vector3 NewScale = new Vector3(1f, 0.75f, 1);

    public void Die(GameObject Object, bool Heavier = false)
    {
        //dying animation
        Object.GetComponent<Rigidbody2D>().freezeRotation = false;
        Object.GetComponent<PlayerControl>().enabled = false;
        Object.GetComponentInChildren<AudioListener>().enabled = false;
        Object.GetComponentInChildren<UniversalAdditionalCameraData>().enabled = false;
        Object.gameObject.tag = "Corpse";
        Object.gameObject.layer = 7;
        Object.gameObject.name = "Corpse";
        if(Heavier)
            Object.GetComponent<Rigidbody2D>().mass = 10;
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
    public void CreateGrabbableObject(GameObject Object, float Xaxis, float Yaxis, bool Symmetrical = false, bool BiggerSize = false)
    {
        GrabbableObject Obj1, Obj2,Obj3;
        if(Symmetrical)
        {
            Obj1 = Instantiate(GrabbablePrefab, Object.transform.position + new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            Obj2 = Instantiate(GrabbablePrefab, Object.transform.position + new Vector3(-Xaxis, -Yaxis, 0), Quaternion.identity);
            if (BiggerSize)
            {
                Obj1.transform.localScale = NewScale;
                Obj2.transform.localScale = NewScale;
            }
            Obj1.transform.SetParent(Object.transform);
            Obj2.transform.SetParent(Object.transform);
        }
        else
        {

            Obj3 = Instantiate(GrabbablePrefab, new Vector3(Xaxis, Yaxis, 0), Quaternion.identity);
            Obj3.transform.SetParent(Object.transform);
            if (BiggerSize)
            {
                Obj3.transform.localScale = NewScale;
            }
        }
    }
}
