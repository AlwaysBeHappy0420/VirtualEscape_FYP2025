using UnityEngine;

public class NewBelt : MonoBehaviour
{
    //Creating New Belt for adjustment purpose
    [SerializeField]
    GameObject HeadPrefab;
    [SerializeField]
    GameObject TailPrefab;
    [SerializeField]
    GameObject[] Content;

    [SerializeField]
    private GameObject ContentPrefab;

    private float Adjustment = 0.1f;

    [SerializeField] private GameObject PressurePlate;
    private Pressureplate PressureScript;

    [Tooltip("This controls the speed of the belt")]
    [Range(1, 10f)]
    public float BeltSpeed = 1.0f;

    [Tooltip("This control the direction of the belt, Choose Only -1 or 1 ")]
    [Range(-1, 1)]
    public int Direction = 1;

    //To adjust the raycast length
    private float Length;

    //to detect only player and corpse
    [SerializeField] private LayerMask Player_CorpseLayer;
    RaycastHit2D[] hitObjects;

    //this is a variable that should controlled by developer to decide if the belt should work or not, default is no
    [SerializeField] private bool IsAlwaysMoving = false;


    private GameObject Head;
    private GameObject Tail;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Head = Instantiate(HeadPrefab, transform.position, Quaternion.identity);
        Tail = Instantiate(TailPrefab, transform.position, Quaternion.identity);
        Tail.transform.position = new Vector3(transform.position.x + (1 + Adjustment) * (Content.Length + 1), transform.position.y, transform.position.z);
        Head.transform.SetParent(transform);
        Tail.transform.SetParent(transform);
        
        for (int i = 0; i < Content.Length; i++)
        {
            Content[i] = Instantiate(ContentPrefab, new Vector3(transform.position.x + (i +1) + Adjustment * (i+1), transform.position.y, transform.position.z), Quaternion.identity);
            Content[i].transform.SetParent(transform);
        }

        Length = Tail.transform.position.x - Head.transform.position.x;

        if (PressurePlate == null)
            return;
        PressureScript = PressurePlate.GetComponent<Pressureplate>();

        if(Direction == 0)
        {
            Debug.LogError("Direction should not be ZERO");
        }
    }

    private void Update()
    {
        if (IsAlwaysMoving)
        {
            Head.GetComponent<Animator>().SetBool("IsRunning", true);
            Head.GetComponent<Animator>().SetFloat("Direction", -Direction);
            for (int i = 0; i < Content.Length; i++)
            {
                Content[i].GetComponent<Animator>().SetBool("IsRunning", true);
                Content[i].GetComponent<Animator>().SetFloat("Direction", -Direction);
            }
            Tail.GetComponent<Animator>().SetBool("IsRunning", true);
            Tail.GetComponent<Animator>().SetFloat("Direction", -Direction);

            hitObjects = Physics2D.RaycastAll(new Vector2(transform.position.x - 0.5f, transform.position.y + 0.75f), Vector2.right, Length + 1, Player_CorpseLayer);

            foreach (RaycastHit2D hit in hitObjects)
            {
                if (!hit)
                {
                    return;
                }
                if (hit.collider.gameObject != null)
                {
                    hit.transform.position += new Vector3(BeltSpeed * Direction * Time.deltaTime, 0, 0);
                }
            }
        }

        //to see if PressureScript is null
        if (PressureScript == null)
            return;

        if (PressureScript.Activated)
        {
            Head.GetComponent<Animator>().SetBool("IsRunning", true);
            Head.GetComponent<Animator>().SetFloat("Direction", -Direction);
            for (int i = 0; i < Content.Length; i++)
            {
                Content[i].GetComponent<Animator>().SetBool("IsRunning", true);
                Content[i].GetComponent<Animator>().SetFloat("Direction", -Direction);
            }
            Tail.GetComponent<Animator>().SetBool("IsRunning", true);
            Tail.GetComponent<Animator>().SetFloat("Direction", -Direction);

            hitObjects = Physics2D.RaycastAll(new Vector2(transform.position.x - 0.5f, transform.position.y + 0.75f), Vector2.right, Length + 1, Player_CorpseLayer);

            foreach (RaycastHit2D hit in hitObjects)
            {
                if (!hit)
                {
                    return;
                }
                if (hit.collider.gameObject != null)
                {
                    hit.transform.position += new Vector3(BeltSpeed * Direction * Time.deltaTime, 0, 0);
                }
            }
        }
        else
        {
            Head.GetComponent<Animator>().SetBool("IsRunning", false);
            for (int i = 0; i < Content.Length; i++)
            {
                Content[i].GetComponent<Animator>().SetBool("IsRunning", false);
            }
            Tail.GetComponent<Animator>().SetBool("IsRunning", false);
        }

    }
}
