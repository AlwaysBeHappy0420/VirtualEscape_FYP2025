using UnityEngine;

public class ClearUI : MonoBehaviour
{
    public GameObject UI;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        UI.SetActive(true);
    }
}
