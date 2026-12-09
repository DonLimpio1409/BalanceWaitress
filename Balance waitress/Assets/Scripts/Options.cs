using UnityEngine;

public class Options : MonoBehaviour
{
    float time = 4f;
    public GameObject optionsMenu;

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
            optionsMenu.SetActive(false);   
        }
    }

    void Update()
    {
        if(time <= 4)
        {
            optionsMenu.SetActive(true);
        }
    } 
}
