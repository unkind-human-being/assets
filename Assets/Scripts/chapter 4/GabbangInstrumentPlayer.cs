using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GabbangInstrumentPlayer : MonoBehaviour
{
    // =====================================================
    // GABBANG IMAGE
    // =====================================================

    [Header("Gabbang Image")]

    public Image gabbangImage;

    public Sprite normalSprite;


    [Tooltip(
        "0 = pressed column 1\n" +
        "1 = pressed column 2\n" +
        "...\n" +
        "7 = pressed column 8"
    )]
    public Sprite[] pressedSprites;


    // =====================================================
    // SOUNDS
    // =====================================================

    [Header("Gabbang Sounds")]

    public AudioSource audioSource;


    [Tooltip(
        "0 = 1st column sound\n" +
        "1 = 2nd column sound\n" +
        "...\n" +
        "7 = 8th column sound"
    )]
    public AudioClip[] noteSounds;


    // =====================================================
    // SETTINGS
    // =====================================================

    [Header("Settings")]

    public float pressedImageTime =
        0.15f;


    // =====================================================
    // EVENT
    // =====================================================

    public event Action<int> KeyPressed;


    private Coroutine pressRoutine;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }


        if (audioSource == null)
        {
            audioSource =
                gameObject.AddComponent<AudioSource>();


            audioSource.playOnAwake =
                false;


            audioSource.loop =
                false;


            audioSource.spatialBlend =
                0f;
        }


        ShowNormal();
    }


    // =====================================================
    // BUTTON FUNCTIONS
    // =====================================================

    public void Press1()
    {
        PressKey(0);
    }


    public void Press2()
    {
        PressKey(1);
    }


    public void Press3()
    {
        PressKey(2);
    }


    public void Press4()
    {
        PressKey(3);
    }


    public void Press5()
    {
        PressKey(4);
    }


    public void Press6()
    {
        PressKey(5);
    }


    public void Press7()
    {
        PressKey(6);
    }


    public void Press8()
    {
        PressKey(7);
    }


    // =====================================================
    // PRESS
    // =====================================================

    public void PressKey(
        int index)
    {
        if (index < 0 ||
            index >= 8)
        {
            return;
        }


        // ==========================================
        // SOUND
        // ==========================================

        if (audioSource != null &&
            noteSounds != null &&
            index < noteSounds.Length &&
            noteSounds[index] != null)
        {
            audioSource.PlayOneShot(
                noteSounds[index]
            );
        }


        // ==========================================
        // VISUAL
        // ==========================================

        if (pressRoutine != null)
        {
            StopCoroutine(
                pressRoutine
            );
        }


        pressRoutine =
            StartCoroutine(
                ShowPressed(
                    index
                )
            );


        // ==========================================
        // NOTIFY CHAPTER MANAGER
        // ==========================================

        KeyPressed?.Invoke(
            index
        );
    }


    // =====================================================
    // PRESSED IMAGE
    // =====================================================

    IEnumerator ShowPressed(
        int index)
    {
        if (gabbangImage != null &&
            pressedSprites != null &&
            index < pressedSprites.Length &&
            pressedSprites[index] != null)
        {
            gabbangImage.sprite =
                pressedSprites[index];
        }


        yield return
            new WaitForSecondsRealtime(
                pressedImageTime
            );


        ShowNormal();


        pressRoutine =
            null;
    }


    // =====================================================
    // NORMAL
    // =====================================================

    public void ShowNormal()
    {
        if (gabbangImage != null &&
            normalSprite != null)
        {
            gabbangImage.sprite =
                normalSprite;
        }
    }
}