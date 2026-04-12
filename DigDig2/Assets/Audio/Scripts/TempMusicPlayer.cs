using UnityEngine;

public class TempMusicPlayer : MonoBehaviour
{
    AudioManager audioManager;

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();

        audioManager?.PlayAudioClip(audioManager.music, transform, true);
    }
}
