using UnityEngine;

public class MainMenuSettingsUI : MonoBehaviour
{
    // =====================================================
    // SETTINGS PAGE
    // =====================================================

    [Header("Settings UI")]

    public GameObject settingsPage;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // Settings hidden when Main Menu first opens.
        if (settingsPage != null)
        {
            settingsPage.SetActive(false);
        }
    }


    // =====================================================
    // OPEN SETTINGS
    // =====================================================

    public void OpenSettings()
    {
        if (settingsPage == null)
        {
            Debug.LogWarning(
                "Settings Page is not assigned."
            );

            return;
        }


        settingsPage.SetActive(true);


        Debug.Log(
            "MAIN MENU SETTINGS OPENED."
        );
    }


    // =====================================================
    // CLOSE SETTINGS
    // =====================================================

    public void CloseSettings()
    {
        if (settingsPage == null)
            return;


        settingsPage.SetActive(false);


        Debug.Log(
            "MAIN MENU SETTINGS CLOSED."
        );
    }


    // =====================================================
    // TOGGLE SETTINGS
    // =====================================================

    public void ToggleSettings()
    {
        if (settingsPage == null)
        {
            Debug.LogWarning(
                "Settings Page is not assigned."
            );

            return;
        }


        bool shouldOpen =
            !settingsPage.activeSelf;


        settingsPage.SetActive(
            shouldOpen
        );


        Debug.Log(
            "MAIN MENU SETTINGS: " +
            (shouldOpen ? "OPEN" : "CLOSED")
        );
    }
}