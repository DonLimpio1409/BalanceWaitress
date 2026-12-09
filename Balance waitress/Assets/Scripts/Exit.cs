using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
public class Exit : MonoBehaviour
{
    float time = 4f;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            time -= Time.deltaTime;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            time = 4f;
        }
    }
    void Update()
    {
        if(time <= 0)
        {
            Application.Quit();
        }
    }
}
