using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
public class Exit : MonoBehaviour
{
    float time = 4f;
    bool playerInside;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            playerInside = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            playerInside = false;
        }
    }
    void Update()
    {
        if(playerInside)
        {
            time -= Time.deltaTime;
        }
        else
        {
            time = 4;
        }
        if(time <= 0)
        {
            Application.Quit();
        }
    }
}
