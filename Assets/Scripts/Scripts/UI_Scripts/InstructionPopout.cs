using UnityEngine;

public class InstructionPopout : MonoBehaviour
{
    [SerializeField] GameObject PanelPopout;

    void Start()
    {
        PanelPopout.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        PanelPopout.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        PanelPopout.SetActive(false);
    }
}
