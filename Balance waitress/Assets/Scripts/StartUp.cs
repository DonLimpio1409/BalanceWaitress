using UnityEditor;
using UnityEngine;

public class StartUp : MonoBehaviour
{
    public GameObject MenuStart;
    public TrayMove trayMove;
    void Start()
    {
        //Encontrar Script
        trayMove = FindFirstObjectByType<TrayMove>();

        MenuStart.SetActive(true);
        Time.timeScale = 0f;
    }

    void Update()
    {
        if(trayMove.startUp)
        {
            MenuStart.SetActive(false);
            Time.timeScale = 1;
        }
    } 
}
