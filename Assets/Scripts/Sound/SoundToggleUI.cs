using UnityEngine;

public class SoundToggleUI : MonoBehaviour
{
    [Header("Sound Buttons")]

    public GameObject soundOnButton;

    public GameObject soundOffButton;


    // =====================================================
    // ENABLE
    // =====================================================

    void OnEnable()
    {
        RefreshUI();
    }


    void Start()
    {
        RefreshUI();
    }


    // =====================================================
    // TOGGLE
    // =====================================================

    public void ToggleSound()
    {
        if (GameAudioManager.Instance == null)
        {
            Debug.LogWarning(
                "GameAudioManager not found."
            );

            return;
        }


        GameAudioManager.Instance
            .ToggleSound();


        RefreshUI();
    }


    // =====================================================
    // REFRESH ICON
    // =====================================================

    public void RefreshUI()
    {
        bool enabled;


        if (GameAudioManager.Instance != null)
        {
            enabled =
                GameAudioManager.Instance
                    .SoundEnabled;
        }
        else
        {
            enabled =
                PlayerPrefs.GetInt(
                    "SoundEnabled",
                    1
                ) == 1;
        }


        if (soundOnButton != null)
        {
            soundOnButton.SetActive(
                enabled
            );
        }


        if (soundOffButton != null)
        {
            soundOffButton.SetActive(
                !enabled
            );
        }
    }
}