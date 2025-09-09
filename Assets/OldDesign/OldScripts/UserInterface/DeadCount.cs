using TMPro;
using UnityEngine;

public class DeadCount : MonoBehaviour
{
    private void FixedUpdate()
    {
        GetComponentInChildren<TextMeshProUGUI>().text = SceneStatus.PlayerDeadCount.ToString();
    }
}
