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
        if(collision.gameObject.layer != GameSceneManager.instance.PlayerLayerIndex) return;
        PanelPopout.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer != GameSceneManager.instance.PlayerLayerIndex) return;
        PanelPopout.SetActive(false);
    }
}
