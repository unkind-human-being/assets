using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainMenu : MonoBehaviour
{
    // =====================================================
    // MAIN MENU SCENE
    // =====================================================

    [Header("Main Menu Scene")]

    public string mainMenuSceneName = "MainMenu";


    // =====================================================
    // RETURN TO MAIN MENU
    // =====================================================

    public void GoToMainMenu()
    {
        Debug.Log(
            "Returning to Main Menu..."
        );


        // ==========================================
        // SAVE CURRENT GAME FIRST
        //
        // Important:
        // Since we are still inside Poblacion,
        // SaveSystem will correctly save:
        //
        // currentScene = Poblacion
        //
        // So START can return here later.
        // ==========================================

        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance.SaveGame();

            Debug.Log(
                "Game saved before returning to menu."
            );
        }
        else
        {
            Debug.LogWarning(
                "AutoSaveManager not found."
            );
        }


        // ==========================================
        // REMOVE ANY PAUSE
        // ==========================================

        PauseController.SetPause(false);


        // ==========================================
        // LOAD MAIN MENU
        // ==========================================

        SceneManager.LoadScene(
            mainMenuSceneName
        );
    }
}