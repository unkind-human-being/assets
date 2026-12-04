using System.Collections;
using UnityEngine;

public class GuideObjectiveUI : MonoBehaviour
{
    public static GuideObjectiveUI Instance;

    // =====================================================
    // UI
    // =====================================================

    [Header("Guide UI")]

    public GameObject followStudentText;

    public GameObject followOldManText;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]

    [Tooltip("How long the text stays visible.")]
    public float displayDuration = 1.5f;

    [Tooltip("How long before the text appears again.")]
    public float repeatDelay = 4f;


    // =====================================================
    // STATE
    // =====================================================

    private Coroutine currentRoutine;

    private bool followingStudent;

    private bool followingOldMan;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        HideEverything();
    }


    // =====================================================
    // STUDENT
    // =====================================================

    public void StartFollowingStudent()
    {
        if (followingStudent)
            return;

        StopCurrentGuide();

        followingStudent = true;
        followingOldMan = false;

        currentRoutine =
            StartCoroutine(
                StudentReminderLoop()
            );

        Debug.Log(
            "GUIDE UI: Follow Student started."
        );
    }


    public void StopFollowingStudent()
    {
        if (!followingStudent)
            return;

        followingStudent = false;

        StopCurrentRoutine();

        HideEverything();

        Debug.Log(
            "GUIDE UI: Follow Student stopped."
        );
    }


    // =====================================================
    // OLD MAN
    // =====================================================

    public void StartFollowingOldMan()
    {
        if (followingOldMan)
            return;

        StopCurrentGuide();

        followingStudent = false;
        followingOldMan = true;

        currentRoutine =
            StartCoroutine(
                OldManReminderLoop()
            );

        Debug.Log(
            "GUIDE UI: Follow Old Man started."
        );
    }


    public void StopFollowingOldMan()
    {
        if (!followingOldMan)
            return;

        followingOldMan = false;

        StopCurrentRoutine();

        HideEverything();

        Debug.Log(
            "GUIDE UI: Follow Old Man stopped."
        );
    }


    // =====================================================
    // STUDENT LOOP
    // =====================================================

    IEnumerator StudentReminderLoop()
    {
        while (followingStudent)
        {
            HideEverything();

            if (followStudentText != null)
            {
                followStudentText.SetActive(true);
            }


            yield return new WaitForSecondsRealtime(
                displayDuration
            );


            if (followStudentText != null)
            {
                followStudentText.SetActive(false);
            }


            yield return new WaitForSecondsRealtime(
                repeatDelay
            );
        }
    }


    // =====================================================
    // OLD MAN LOOP
    // =====================================================

    IEnumerator OldManReminderLoop()
    {
        while (followingOldMan)
        {
            HideEverything();

            if (followOldManText != null)
            {
                followOldManText.SetActive(true);
            }


            yield return new WaitForSecondsRealtime(
                displayDuration
            );


            if (followOldManText != null)
            {
                followOldManText.SetActive(false);
            }


            yield return new WaitForSecondsRealtime(
                repeatDelay
            );
        }
    }


    // =====================================================
    // STOP CURRENT GUIDE
    // =====================================================

    void StopCurrentGuide()
    {
        followingStudent = false;
        followingOldMan = false;

        StopCurrentRoutine();

        HideEverything();
    }


    void StopCurrentRoutine()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);

            currentRoutine = null;
        }
    }


    // =====================================================
    // HIDE
    // =====================================================

    void HideEverything()
    {
        if (followStudentText != null)
        {
            followStudentText.SetActive(false);
        }

        if (followOldManText != null)
        {
            followOldManText.SetActive(false);
        }
    }
}