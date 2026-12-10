using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Options : MonoBehaviour
{
    public float time = 4f;
    public bool playerInside;
    public GameObject optionsMenu;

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
            optionsMenu.SetActive(false);
        }
        if(time <= 0)
        {
            optionsMenu.SetActive(true);
        }
    } 
}
