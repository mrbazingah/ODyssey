using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    AudioSource musicSource;
    [SerializeField] AudioMixerSnapshot paused, unpaused, high;
    [SerializeField] float timeToStart, timeToHigh, highTime;

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        if(SceneManager.GetActiveScene().name == "Level1")
        {
            paused.TransitionTo(0f);
        }
        else
        {
            unpaused.TransitionTo(highTime);
        }
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnLoadScene;
    }

    void OnLoadScene(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == "Level1")
        {
            paused.TransitionTo(timeToStart);
        }
    }

    public void OnStartGame(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            unpaused.TransitionTo(timeToStart);
        }
    }

    public void StartHighMusic()
    {
        StartCoroutine(StartHighMusicCoRoutine());
    }
    IEnumerator StartHighMusicCoRoutine()
    {
        high.TransitionTo(timeToHigh);
        yield return new WaitForSeconds(timeToHigh);
        
        unpaused.TransitionTo(highTime);
    }
}
