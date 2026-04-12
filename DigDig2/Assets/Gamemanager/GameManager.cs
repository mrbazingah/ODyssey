using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject deathMenu;
    [SerializeField] GameObject settingMenu;

    public bool alive { get; private set; }
    PlayerMovement playerMovement;
    PlayerShooting playerShooting;

    private void Awake()
    {
        alive = true;
    }

    private void Start()
    {
        playerMovement = PlayerMovement.instance;
        playerShooting = FindAnyObjectByType<PlayerShooting>();
    }

    public void Die()
    {
        alive = false;

        deathMenu.SetActive(!alive);
        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = !alive;

        if (playerMovement) { playerMovement.SetCanMove(alive); }
        if (playerShooting) { playerShooting.PauseShooting(alive); }
            
    }

    public void Replay()
    {
        Debug.Log("Replay");
        alive = true;

        deathMenu.SetActive(!alive);
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = !alive;

        playerMovement.SetCanMove(alive);
        playerShooting.PauseShooting(alive);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnOpenSettingsMenu()
    {
        settingMenu.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}