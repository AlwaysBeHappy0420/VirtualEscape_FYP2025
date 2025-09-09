using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class MechanicsStatic : MonoBehaviour
{
    [SerializeField] private GameObject CorpsePrefab;
    [SerializeField] private GameObject GrabbablePrefab;
    protected float GeneralWaitTime = 0.0f;
    private Vector3 NewScale = new Vector3(0.9f, 1.5f, 1);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Object">game object that is needed to die</param>
    /// <param name="Heavier">changing the rigidbody mass</param>
    /// <returns>Returning a corpse gameObject that is going to be spawned at the position</returns>
    public GameObject DieAndCreateGrabbableObject(GameObject Object, bool Heavier = false)
    {
        if(Object == null)
        {
            return Object;
        }
        //to note down player last position when die
        Vector3 DyingPosition = Object.transform.position;
        Object.transform.position = PlayerStatus.PlayerLastPosition;

        //Generate Corpse, using a variable to detect
        GameObject Corpse = Instantiate(CorpsePrefab, DyingPosition, Quaternion.identity);
       
        //to be free to move and rotate
        Corpse.GetComponent<Rigidbody2D>().freezeRotation = false;

        if (Heavier)
            Corpse.GetComponent<Rigidbody2D>().mass = 5;

        //Increase Corpse Count
        if (SceneStatus.CorspeCountCheck())
        {
            if (SceneStatus.AdditionalCorpseCountInScene < SceneStatus.AdditionalCorpseLimit) SceneStatus.IncreaseAdditionalCorspeCount();
            else SceneStatus.IncreasePlayerOwnedCorspeCount();
        }

        GameObject Obj3;
        //Create Grabbable Event
        Obj3 = Instantiate(GrabbablePrefab, DyingPosition, Quaternion.identity);
        Obj3.GetComponentInChildren<SpriteRenderer>().enabled = false;
        Obj3.transform.SetParent(Corpse.transform);
        Obj3.transform.localScale += NewScale;

        SceneStatus.PlayerDeadCount++;

        return Corpse;
    }
}
