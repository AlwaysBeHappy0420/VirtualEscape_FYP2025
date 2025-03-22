using TMPro;
using UnityEngine;

public class StatueUI : MonoBehaviour
{
    [SerializeField] private GameObject RedCorpse;
    [SerializeField] private GameObject BlueCorpse;

    private void FixedUpdate()
    {
        if(SceneStatus.AdditionalCorpseLimit>0)
        {
            RedCorpse.SetActive(true);
            BlueCorpse.SetActive(true);
            RedCorpse.GetComponentInChildren<TextMeshProUGUI>().text = "x "+ SceneStatus.PlayerOwnedCorpseLimit;
            BlueCorpse.GetComponentInChildren<TextMeshProUGUI>().text = "x " + SceneStatus.AdditionalCorpseLimit;
        }
        else if(SceneStatus.AdditionalCorpseLimit<=0)
        {
            RedCorpse.SetActive(false);
            BlueCorpse.SetActive(false);
        }
    }
}
