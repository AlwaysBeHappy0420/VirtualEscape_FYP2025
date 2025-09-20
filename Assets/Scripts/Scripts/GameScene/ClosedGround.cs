using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class ClosedGround : MonoBehaviour
{
    [HideIf("DetectActivated")] public FunctionSelected func;
    public bool DetectActivated = false;
    
    [System.Serializable]
    public enum FunctionSelected
    {
        Deactivate,
        Activate
    }

    [SerializeField] GameObject _closedGround;
    void Update()
    {
        if (DetectActivated)
        {
            _closedGround.SetActive(gameObject.GetComponent<Obstacles>().Activated);
            return;
        }

        if (func == FunctionSelected.Deactivate)
        {
            if (gameObject.GetComponent<Obstacles>().Activated)
            {
                _closedGround.SetActive(false);
            }
        }
        else if (func == FunctionSelected.Activate)
        {
            if (gameObject.GetComponent<Obstacles>().Activated)
            {
                _closedGround.SetActive(true);
            }
        }
    }
}
