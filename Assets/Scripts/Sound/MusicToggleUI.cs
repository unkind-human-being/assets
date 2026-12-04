using UnityEngine;

public class MusicToggleUI : MonoBehaviour
{
    [Header("Music Buttons")]

    public GameObject musicOnButton;

    public GameObject musicOffButton;


    void Start()
    {
        RefreshUI();
    }


    void OnEnable()
    {
        RefreshUI();
    }


    // =====================================================
    // PLAYER PRESSES MUSIC BUTTON
    // =====================================================

    public void ToggleMusic()
    {
        if (GameAudioManager.Instance == null)
        {
            Debug.LogWarning(
                "GameAudioManager not found."
            );

            return;
        }


        GameAudioManager.Instance
            .ToggleMusic();


        RefreshUI();
    }


    // =====================================================
    // REFRESH ICON
    // =====================================================

    public void RefreshUI()
    {
        bool musicEnabled = true;


        if (GameAudioManager.Instance != null)
        {
            musicEnabled =
                GameAudioManager.Instance
                    .MusicEnabled;
        }
        else
        {
            musicEnabled =
                PlayerPrefs.GetInt(
                    "MusicEnabled",
                    1
                ) == 1;
        }


        // Music ON icon
        if (musicOnButton != null)
        {
            musicOnButton.SetActive(
                musicEnabled
            );
        }


        // Muted music icon
        if (musicOffButton != null)
        {
            musicOffButton.SetActive(
                !musicEnabled
            );
        }
    }
}