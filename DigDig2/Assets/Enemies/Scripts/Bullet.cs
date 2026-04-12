using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float damage;
    [SerializeField] float autoDestroyTime = 5;

    PlayerHealth playerHealth;

    private void Awake()
    {
        Invoke(nameof(Destroy), autoDestroyTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy"))
        {
            playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                DealDamage();
            }

            Destroy(gameObject);
        }
    }

    void DealDamage()
    {
        playerHealth.TakeDamage(damage);
    }

    void Destroy()
    {
        Destroy(gameObject);
    }
}