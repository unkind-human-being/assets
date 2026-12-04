using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance;


    // =====================================================
    // BACKGROUND MUSIC
    // =====================================================

    [Header("Background Music")]

    public AudioSource musicSource;

    public AudioClip backgroundMusic;


    // =====================================================
    // SOUND EFFECTS
    // =====================================================

    [Header("Sound Effects")]

    public AudioSource sfxSource;


    // =====================================================
    // DIALOGUE SOUNDS
    // =====================================================

    [Header("Dialogue Pop Sounds")]

    public AudioClip playerDialoguePopSound;

    public AudioClip npcDialoguePopSound;


    [Range(0f, 1f)]
    public float dialogueVolume = 1f;


    // =====================================================
    // PLAYER PREF KEYS
    // =====================================================

    private const string MusicPref =
        "MusicEnabled";

    private const string SoundPref =
        "SoundEnabled";


    // =====================================================
    // STATES
    // =====================================================

    public bool MusicEnabled
    {
        get
        {
            return PlayerPrefs.GetInt(
                MusicPref,
                1
            ) == 1;
        }
    }


    public bool SoundEnabled
    {
        get
        {
            return PlayerPrefs.GetInt(
                SoundPref,
                1
            ) == 1;
        }
    }


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }


        Instance = this;

        DontDestroyOnLoad(
            gameObject
        );


        // ==========================================
        // MUSIC SOURCE
        // ==========================================

        if (musicSource == null)
        {
            AudioSource[] sources =
                GetComponents<AudioSource>();


            if (sources.Length > 0)
            {
                musicSource =
                    sources[0];
            }
        }


        // ==========================================
        // SFX SOURCE
        // ==========================================

        if (sfxSource == null)
        {
            AudioSource[] sources =
                GetComponents<AudioSource>();


            if (sources.Length > 1)
            {
                sfxSource =
                    sources[1];
            }
            else
            {
                sfxSource =
                    gameObject.AddComponent<AudioSource>();
            }
        }


        SetupMusic();

        SetupSFX();
    }


    // =====================================================
    // MUSIC SETUP
    // =====================================================

    void SetupMusic()
    {
        if (musicSource == null)
        {
            Debug.LogWarning(
                "Music AudioSource is missing."
            );

            return;
        }


        if (backgroundMusic != null)
        {
            musicSource.clip =
                backgroundMusic;
        }


        musicSource.loop = true;

        musicSource.playOnAwake = true;

        musicSource.spatialBlend = 0f;


        if (!musicSource.isPlaying &&
            musicSource.clip != null)
        {
            musicSource.Play();
        }


        ApplyMusicSetting();
    }


    // =====================================================
    // SFX SETUP
    // =====================================================

    void SetupSFX()
    {
        if (sfxSource == null)
            return;


        sfxSource.loop = false;

        sfxSource.playOnAwake = false;

        sfxSource.spatialBlend = 0f;
    }


    // =====================================================
    // MUSIC
    // =====================================================

    public void ToggleMusic()
    {
        SetMusicEnabled(
            !MusicEnabled
        );
    }


    public void SetMusicEnabled(
        bool enabled)
    {
        PlayerPrefs.SetInt(
            MusicPref,
            enabled ? 1 : 0
        );


        PlayerPrefs.Save();


        ApplyMusicSetting();


        Debug.Log(
            "MUSIC: " +
            (enabled ? "ON" : "OFF")
        );
    }


    void ApplyMusicSetting()
    {
        if (musicSource == null)
            return;


        musicSource.mute =
            !MusicEnabled;
    }


    // =====================================================
    // SOUND / SFX
    // =====================================================

    public void ToggleSound()
    {
        SetSoundEnabled(
            !SoundEnabled
        );
    }


    public void SetSoundEnabled(
        bool enabled)
    {
        PlayerPrefs.SetInt(
            SoundPref,
            enabled ? 1 : 0
        );


        PlayerPrefs.Save();


        Debug.Log(
            "SOUND / SFX: " +
            (enabled ? "ON" : "OFF")
        );
    }


    // =====================================================
    // GENERIC SOUND
    // =====================================================

    public void PlaySound(
        AudioClip clip,
        float volume = 1f)
    {
        if (!SoundEnabled)
            return;


        if (sfxSource == null)
            return;


        if (clip == null)
            return;


        sfxSource.PlayOneShot(
            clip,
            volume
        );
    }


    // =====================================================
    // NPC DIALOGUE POP
    // =====================================================

    public void PlayNPCDialoguePop()
    {
        PlaySound(
            npcDialoguePopSound,
            dialogueVolume
        );
    }


    // =====================================================
    // PLAYER DIALOGUE POP
    // =====================================================

    public void PlayPlayerDialoguePop()
    {
        PlaySound(
            playerDialoguePopSound,
            dialogueVolume
        );
    }
}