using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu instance { get; private set; }

    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject settingMenu;

    AudioManager audioManager;

    [field:SerializeField] public bool isPaused { get; private set; }

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }

        pauseMenu.SetActive(false);
        settingMenu.SetActive(false);
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!pauseMenu.activeSelf)
            {
                OpenPauseMenu();
            }
            else
            {
                ClosePauseMenu();
            }
        }
    }

    public void OpenPauseMenu()
    {
        isPaused = true;

        pauseMenu.SetActive(isPaused);
        settingMenu.SetActive(false);

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = isPaused;

        PlayerMovement.instance.SetCanMove(!isPaused);
    }

    public void ClosePauseMenu()
    {
        isPaused = false;

        pauseMenu.SetActive(isPaused);
        settingMenu.SetActive(isPaused);

        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = isPaused;

        PlayerMovement.instance.SetCanMove(!isPaused);

        audioManager.ChangeSettings();
    }

    public void OpenSettingsMenu()
    {
        pauseMenu.SetActive(false);
        settingMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Gay");
    }
}
