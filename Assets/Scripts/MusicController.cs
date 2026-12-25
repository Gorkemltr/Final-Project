using UnityEngine;

public class MusicController : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioSource backgroundMusic;

    [Header("UI References")]
    public GameObject gameOverPanel;

    private bool musicStopped = false;

    private void Start()
    {
        if (backgroundMusic == null ||
            gameOverPanel == null)
        {
            Debug.LogError(
                "MusicController references are missing!"
            );

            enabled = false;
            return;
        }

        backgroundMusic.loop = true;

        if (!backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }

    private void Update()
    {
        if (gameOverPanel.activeInHierarchy &&
            !musicStopped)
        {
            StopMusic();
        }
    }

    public void StopMusic()
    {
        backgroundMusic.Stop();
        musicStopped = true;
    }

    public void PlayMusic()
    {
        backgroundMusic.Play();
        musicStopped = false;
    }
}