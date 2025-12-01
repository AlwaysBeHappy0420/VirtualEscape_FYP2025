using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WarningLight : MonoBehaviour
{
    bool Increasing = false;
    // Update is called once per frame
    void Update()
    {

        if(GetComponent<Light2D>().intensity <= 0.0f) Increasing = true;
        else if(GetComponent<Light2D>().intensity >= 15.0f)Increasing = false;

        if(Increasing) GetComponent<Light2D>().intensity += Time.deltaTime * 20f;
        else GetComponent<Light2D>().intensity -= Time.deltaTime * 20.0f;
    }
}
