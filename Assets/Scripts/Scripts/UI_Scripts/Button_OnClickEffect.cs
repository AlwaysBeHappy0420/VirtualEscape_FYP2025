using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Button_OnClickEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler

{
    TMP_Text child;

    public void OnPointerDown(PointerEventData eventData)
    {
        child.color = new Color(0.5f, 0.5f, 0.5f, 1);
        child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y - 5f, child.transform.position.z);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        child.color = new Color(1, 1, 1, 1);
        child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y + 5f, child.transform.position.z);
    }

    void Awake()
    {
        child = GetComponentInChildren<TMP_Text>();
    }

    
}
