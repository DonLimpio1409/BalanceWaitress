using UnityEngine;

public class Arrow : MonoBehaviour
{
    public GameObject end;
    void Update()
    {
        transform.LookAt(end.transform);
    }
}
