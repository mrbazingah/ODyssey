using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScript : MonoBehaviour
{
    [SerializeField] Image splashImage;
    [SerializeField] Color transparentColor;
    [SerializeField] Color normalColor;
    [SerializeField] float animationDuration;
    [SerializeField] float delay;

    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(StartTimer());
    }

    IEnumerator StartTimer()
    {
        yield return new WaitForSeconds(animationDuration);

        yield return new WaitForSeconds(delay);

        animator.SetBool("Change", true);

        yield return new WaitForSeconds(animationDuration);

        SceneManager.LoadScene("MainScene");
    }
}
