using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float health;

    public void TakeDamage(float damage)
    {
        damage /= health;
        HighManager.instance.Damage(damage);
    }

    public void Death()
    {
        animator.SetTrigger("Die");
        EndGame();
    }

    public void EndGame()
    {
        PlayerMovement.instance.SetCanMove(false);
        foreach (Canvas can in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            can.gameObject.SetActive(false);
        }
        FindAnyObjectByType<Timer>().OpenCanvas();
        StartCoroutine(DeathAnim());
    }

    IEnumerator DeathAnim()
    {
        yield return new WaitForSeconds(3);
        Time.timeScale = 0f;
    }
}
