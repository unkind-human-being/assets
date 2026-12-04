using UnityEngine;

public class PlayerFootstepAudio : MonoBehaviour
{
    // =====================================================
    // COMPONENTS
    // =====================================================

    [Header("Player Components")]

    public Rigidbody2D rb;

    public AudioSource footstepSource;


    // =====================================================
    // FOOTSTEP AUDIO
    // =====================================================

    [Header("Footstep Sounds")]

    public AudioClip leftFootstep;

    public AudioClip rightFootstep;


    // =====================================================
    // SETTINGS
    // =====================================================

    [Header("Footstep Settings")]

    [Tooltip(
        "Time between each footstep while walking."
    )]
    public float stepInterval = 0.35f;


    [Tooltip(
        "How fast the player must move before footsteps play."
    )]
    public float minimumSpeed = 0.1f;


    [Range(0f, 1f)]
    public float footstepVolume = 0.6f;


    // =====================================================
    // STATE
    // =====================================================

    private float stepTimer;

    private bool useLeftFoot = true;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (rb == null)
        {
            rb =
                GetComponent<Rigidbody2D>();
        }


        if (footstepSource == null)
        {
            footstepSource =
                GetComponent<AudioSource>();
        }


        if (footstepSource == null)
        {
            footstepSource =
                gameObject.AddComponent<AudioSource>();
        }


        footstepSource.playOnAwake = false;

        footstepSource.loop = false;

        footstepSource.spatialBlend = 0f;
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        // ==========================================
        // PAUSED
        // ==========================================

        if (PauseController.IsGamePaused)
        {
            ResetFootsteps();
            return;
        }


        // ==========================================
        // CHECK MOVEMENT
        // ==========================================

        if (rb == null)
            return;


        float speed =
            rb.linearVelocity.magnitude;


        // ==========================================
        // PLAYER NOT MOVING
        // ==========================================

        if (speed <
            minimumSpeed)
        {
            ResetFootsteps();
            return;
        }


        // ==========================================
        // SOUND DISABLED
        // ==========================================

        if (GameAudioManager.Instance != null &&
            !GameAudioManager.Instance.SoundEnabled)
        {
            return;
        }


        // ==========================================
        // STEP TIMER
        // ==========================================

        stepTimer +=
            Time.deltaTime;


        if (stepTimer >=
            stepInterval)
        {
            PlayFootstep();

            stepTimer = 0f;
        }
    }


    // =====================================================
    // PLAY FOOTSTEP
    // =====================================================

    void PlayFootstep()
    {
        if (footstepSource == null)
            return;


        AudioClip clip;


        if (useLeftFoot)
        {
            clip =
                leftFootstep;
        }
        else
        {
            clip =
                rightFootstep;
        }


        if (clip != null)
        {
            footstepSource.PlayOneShot(
                clip,
                footstepVolume
            );
        }


        // Alternate:
        // Left → Right → Left → Right
        useLeftFoot =
            !useLeftFoot;
    }


    // =====================================================
    // RESET
    // =====================================================

    void ResetFootsteps()
    {
        stepTimer = 0f;
    }
}