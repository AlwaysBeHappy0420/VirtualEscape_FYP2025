using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Button_OnClickEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    TMP_Text child;
    AudioSource player;
    AudioClip HoverEffect;
    AudioClip PressedEffect;

    private void Awake() 
    {
        HoverEffect = Resources.Load<AudioClip>("New/SoundEffects/Finished_ButtonSelection");
        PressedEffect = Resources.Load<AudioClip>("New/SoundEffects/Finished_ButtonPressed");
        child = GetComponentInChildren<TMP_Text>();
    }
    void Start()
    {
        if(gameObject.GetComponent<AudioSource>() == null)
        {
            player = gameObject.AddComponent<AudioSource>();
            GameSaveData.instance.SFXList.Add(player);
            GameSaveData.instance.RefreshSFXSourceVolume();
            player.playOnAwake = false;
        }        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        player.PlayOneShot(PressedEffect);
        if(child == null) return;
        child.color = new Color(0.5f, 0.5f, 0.5f, 1);
        if(SceneManager.GetActiveScene().name == "MainMenu") child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y - 0.1f, child.transform.position.z);
        else child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y - 5f, child.transform.position.z);
        
    }

    public void OnPointerUp(PointerEventData eventData)
    {
                if(child == null) return;
        child.color = new Color(1, 1, 1, 1);
        if(SceneManager.GetActiveScene().name == "MainMenu") child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y + 0.1f, child.transform.position.z);
        else child.transform.position = new Vector3(child.transform.position.x, child.transform.position.y + 5f, child.transform.position.z);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        player.PlayOneShot(HoverEffect);
                if(child == null) return;
        GetComponentInChildren<TMP_Text>().fontSize *= 1.1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
                if(child == null) return;
        GetComponentInChildren<TMP_Text>().fontSize /= 1.1f;
    }
}
