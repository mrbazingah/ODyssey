using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemies;

    private void Start()
    {
        foreach (GameObject go in enemies)
        {
            go.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            foreach (GameObject go in enemies)
            {
                if(go != null)
                {
                    go.SetActive(true);
                }
            }
        }
    }
}
