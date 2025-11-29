using UnityEngine;
using UnityEngine.EventSystems;

public class OptionSelection : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
{
    AudioSource player;

    AudioClip HoverEffect;
    AudioClip PressedEffect;

    void Awake()
    {
        HoverEffect = Resources.Load<AudioClip>("New/SoundEffects/Finished_OptionHover");
        PressedEffect = Resources.Load<AudioClip>("New/SoundEffects/Finished_ButtonPressed");
    }
    void Start()
    {
        if(player == null)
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
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        player.PlayOneShot(HoverEffect);
    }
}
