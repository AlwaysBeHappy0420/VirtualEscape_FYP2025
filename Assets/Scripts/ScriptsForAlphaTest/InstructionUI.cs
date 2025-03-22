using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InstructionUI : MonoBehaviour
{
    [SerializeField] private GameObject CorpseText;
    [SerializeField] private GameObject JumpText;

    [SerializeField] private GameObject TextBefore;
    [SerializeField] private GameObject TextAfterPP;

    [SerializeField] private GameObject PressurePlate;

    [SerializeField] private TextMeshProUGUI SeeSawSpike;
    [SerializeField] private GameObject CheckPoint;
    private bool Once = false;

    [SerializeField] private GameObject PressurePlateToggle;
    [SerializeField] private GameObject FlameText;

    [SerializeField] private float Frequency = 0.5f;
    private float timer = 0.0f;
    private bool refresh = false;

    private void Start()
    {
        StartCoroutine(Wait());
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= Frequency)
        {
            refresh = !refresh;
            if (!refresh)
            {
                transform.position += new Vector3(0, 0.1f, 0);
            }
            else
            {
                transform.position -= new Vector3(0, 0.1f, 0);
            }
            timer = 0.0f;
        }

        if (PressurePlate.GetComponent<Pressureplate>().Activated)
        {
            TextBefore.SetActive(false);
            TextAfterPP.SetActive(true);
        }
        else
        {
            TextBefore.SetActive(true);
            TextAfterPP.SetActive(false);
        }

        if(PlayerStatus.PlayerLastPosition == CheckPoint.transform.position && !Once)
        {
            StartCoroutine(SeeSawWait());
        }

        if (PressurePlateToggle.GetComponent<Pressureplate>().Activated)
        {
            FlameText.SetActive(false);
        }
        else
        {
            FlameText.SetActive(true);
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(5.0f);
        CorpseText.SetActive(false);
        JumpText.SetActive(true);
        yield break;
    }
    
    IEnumerator SeeSawWait()
    {
        yield return new WaitForSeconds(2.0f);
        SeeSawSpike.text = "a SeeSaw \n \n \n \n .";
        StartCoroutine(SeeSawWait2());
        yield break;
    }

    IEnumerator SeeSawWait2()
    {
        yield return new WaitForSeconds(2f);
        SeeSawSpike.text = "a SeeSaw \n \n \n \n ..";
        StartCoroutine(SeeSawWait3());
        yield break;
    }

    IEnumerator SeeSawWait3()
    {
        yield return new WaitForSeconds(2f);
        SeeSawSpike.text = "a SeeSaw \n \n \n \n ...";
        StartCoroutine(SeeSawWait4());
        yield break;
    }

    IEnumerator SeeSawWait4()
    {
        yield return new WaitForSeconds(2.0f);
        SeeSawSpike.text = "a SeeSaw \n \n \n \n ... with sticky Spike";
        Once = true;
        yield break;
    }
}
