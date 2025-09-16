using System.Collections;
using UnityEngine;

public class ClosedGround : MonoBehaviour
{
    public FunctionSelected func;
    
    [System.Serializable]
    public enum FunctionSelected
    {
        Deactivate,
        Activate
    }

    [SerializeField] GameObject _closedGround;
    void Update()
    {
        if (func == FunctionSelected.Deactivate)
        {
            if (gameObject.GetComponent<Obstacles>().Activated)
            {
                _closedGround.SetActive(false);
                Destroy(this);
            }
        }
        else if (func == FunctionSelected.Activate)
        {
            if (gameObject.GetComponent<Obstacles>().Activated)
            {
                _closedGround.SetActive(true);
                Destroy(this);
            }
        }
    }
}
