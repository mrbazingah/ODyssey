using UnityEngine;

public class AudioFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] bool isMusic; 

    public bool GetIsMusic
    {
        get { return isMusic; }
        set { isMusic = value; }
    }

    void Update()
    {
        if (target != null)
        {
            transform.position = target.position;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
