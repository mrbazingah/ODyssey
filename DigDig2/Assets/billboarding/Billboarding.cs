using UnityEngine;

public class Billboarding : MonoBehaviour
{
    Camera main;
    private void Start()
    {
        main = Camera.main;
    }
    private void Update()
    {
        transform.LookAt(main.transform);
    }
}

