using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public List<Sequence> Sequences;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ExecuteSequence());
    }

    private IEnumerator ExecuteSequence()
    {
        foreach(Sequence sequence in Sequences)
        {
            sequence.Execute();

            yield return new WaitUntil(() => sequence.Finished());
        }
    }
}
