using TMPro;
using UnityEngine;

public class CorpseLimit : MonoBehaviour
{
    private void FixedUpdate()
    {
        GetComponentInChildren<TextMeshProUGUI>().text = (SceneStatus.PlayerOwnedCorpseLimit + SceneStatus.AdditionalCorpseLimit).ToString();
    }
}
