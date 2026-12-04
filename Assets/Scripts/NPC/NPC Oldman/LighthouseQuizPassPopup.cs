using UnityEngine;
using UnityEngine.UI;

public class LighthouseQuizPassPopup : MonoBehaviour
{
    public static LighthouseQuizPassPopup Instance;


    // =====================================================
    // POPUP
    // =====================================================

    [Header("Pass Popup")]

    public GameObject popupRoot;

    public Button viewJournalButton;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Journal")]

    public GameObject journalRoot;

    public GameObject chapterOverview;


    // =====================================================
    // START
    // =====================================================

    void Awake()
    {
        Instance = this;
    }


    void Start()
    {
        if (popupRoot != null)
        {
            popupRoot.SetActive(false);
        }


        if (viewJournalButton != null)
        {
            viewJournalButton.onClick.RemoveListener(
                ViewJournal
            );


            viewJournalButton.onClick.AddListener(
                ViewJournal
            );
        }
    }


    // =====================================================
    // SHOW
    // =====================================================

    public void ShowPassPopup()
    {
        PauseController.SetPause(
            true
        );


        if (popupRoot != null)
        {
            popupRoot.SetActive(true);

            popupRoot.transform.SetAsLastSibling();
        }


        Debug.Log(
            "[LIGHTHOUSE] Quiz Pass popup displayed."
        );
    }


    // =====================================================
    // VIEW JOURNAL
    // =====================================================

    public void ViewJournal()
    {
        // ==========================================
        // CLOSE POPUP
        // ==========================================

        if (popupRoot != null)
        {
            popupRoot.SetActive(false);
        }


        // ==========================================
        // OPEN JOURNAL
        // ==========================================

        if (journalRoot != null)
        {
            journalRoot.SetActive(true);
        }


        if (chapterOverview != null)
        {
            chapterOverview.SetActive(true);
        }


        // We keep gameplay paused while
        // the Journal is open.
        PauseController.SetPause(
            true
        );


        Debug.Log(
            "[LIGHTHOUSE] Opening Journal after quiz."
        );
    }
}