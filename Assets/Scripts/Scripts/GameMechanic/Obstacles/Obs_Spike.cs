using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Spike : Obstacles
{
    public bool Saw = false;
    public bool spikeParent = false;
    public List<Sprite> spriteList;
    private int spriteIndex;
    public bool _lockCorpse = false;

    protected override void Start()
    {
        if (Saw) return;
        if (!spikeParent)
        {
            spriteIndex = Random.Range(0, spriteList.Count);
            GetComponent<SpriteRenderer>().sprite = spriteList[spriteIndex];
        }
        else
        {
            foreach(SpriteRenderer component in GetComponentsInChildren<SpriteRenderer>(true))
            {
                spriteIndex = Random.Range(0, spriteList.Count);
                component.sprite = spriteList[spriteIndex];
            }
        }
    }
    protected override void OnCollisionEnter2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                Activated = true;
                PlayerMovementScript.instance.SetPlayerStatus(true,_lockCorpse);
                TriggerInGameEvent();
                break;
        }
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
        switch (other.collider.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.CorpseLayerIndex:
                Activated = false;
                break;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
