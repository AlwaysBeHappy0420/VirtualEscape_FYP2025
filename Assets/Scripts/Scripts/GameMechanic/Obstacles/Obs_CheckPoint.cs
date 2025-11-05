using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Obs_CheckPoint : Obstacles
{
    [SerializeField] GameObject RespawnPoint;
    [SerializeField] Sprite ClosedSprite;
    [SerializeField] Sprite OpenedSprite;

    Animator animator;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (SaveSystem.GetData(SceneManager.GetActiveScene().name) == null) return;
        if(SaveSystem.GetData(SceneManager.GetActiveScene().name).SavedPosition != RespawnPoint.transform.position)
        {
            animator.SetBool("Work", false);
            spriteRenderer.sprite = ClosedSprite;
            Activated = false;
        }
    }
    protected override void OnCollisionEnter2D(Collision2D other)
    {
    }

    protected override void OnCollisionExit2D(Collision2D other)
    {
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.gameObject.layer)
        {
            case int layerindex when layerindex == GameSceneManager.instance.PlayerLayerIndex:
                SaveSystem.Save(SceneManager.GetActiveScene().name, RespawnPoint);
                TriggerInGameEvent();
                animator.SetBool("Work",true);
                spriteRenderer.sprite = OpenedSprite;
                Activated = true;
                break;
        }
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
    }
}
