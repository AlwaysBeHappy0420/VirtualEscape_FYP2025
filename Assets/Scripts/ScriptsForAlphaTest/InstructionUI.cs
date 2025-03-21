using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InstructionUI : Jumping
{
    [SerializeField] private GameObject CorpseText;
    [SerializeField] private GameObject JumpText;
    
    private void Start()
    {
        StartCoroutine(Wait());
    }

    

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(5.0f);
        CorpseText.SetActive(false);
        JumpText.SetActive(true);
        yield break;
    }
}
