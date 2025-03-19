using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField] protected GameObject PlayerPrefab;
    [SerializeField] private GameObject GrabbablePrefab;
    private Vector3 NewScale = new Vector3(0.9f, 1.5f, 1);

    public void Die(GameObject Object, bool Heavier = false)
    {
        //dying animation
        Object.GetComponent<Rigidbody2D>().freezeRotation = false;
        Object.GetComponent<PlayerControl>().enabled = false;
        Object.gameObject.tag = "Corpse";
        Object.gameObject.layer = 7;
        Object.gameObject.name = "Corpse";
        if (Heavier)
            Object.GetComponent<Rigidbody2D>().mass = 10;
        if (SceneStatus.CorspeCountCheck())
        {
            Instantiate(PlayerPrefab, PlayerStatus.PlayerLastPosition, Quaternion.identity);
            SceneStatus.IncreaseDeadCount();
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
    public void CreateGrabbableObject(GameObject Object, float Xaxis, float Yaxis, bool BiggerSize = false)
    {
        GameObject Obj3;
        
        Obj3 = Instantiate(GrabbablePrefab, new Vector3(Object.transform.position.x + Xaxis, Object.transform.position.y + Yaxis, 0), Quaternion.identity);
        Obj3.transform.SetParent(Object.transform);
        if (BiggerSize)
        {
            Obj3.transform.localScale += NewScale;
        }

    }
}
