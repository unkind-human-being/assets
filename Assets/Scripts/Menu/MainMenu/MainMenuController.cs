using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    // =====================================================
    // MAIN MENU
    // =====================================================

    [Header("Main Menu")]

    [Tooltip("Main screen containing START and GAME.")]
    public GameObject mainPanel;

    [Tooltip("Panel/object containing NEW GAME and LOAD GAME.")]
    public GameObject gameOptionsPanel;


    // =====================================================
    // CHARACTER SETUP
    // =====================================================

    [Header("Character Setup")]

    public GameObject characterSetupPanel;

    public TMP_InputField playerNameInput;

    public Image characterPreview;


    // =====================================================
    // CHARACTER PREVIEW
    // =====================================================

    [Header("Character Preview Sprites")]

    public Sprite malePreview;

    public Sprite femalePreview;


    // =====================================================
    // GENDER BUTTONS
    // =====================================================

    [Header("Gender Buttons")]

    public Button maleButton;

    public Button femaleButton;


    [Header("Pressed Gender Button Objects")]

    public GameObject maleButtonPressed;

    public GameObject femaleButtonPressed;


    // =====================================================
    // MENU BUTTONS
    // =====================================================

    [Header("Menu Buttons")]

    [Tooltip(
        "Main START button. Continues saved game."
    )]
    public Button continueButton;


    [Tooltip(
        "LOAD GAME button inside GAME menu."
    )]
    public Button loadGameButton;


    // =====================================================
    // SCENE
    // =====================================================

    [Header("First Game Scene")]

    public string firstGameScene =
        "Poblacion";


    // =====================================================
    // CHARACTER STATE
    //
    // 0 = Male
    // 1 = Female
    // =====================================================

    private int selectedGender = 0;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // ==========================================
        // MAIN MENU
        // ==========================================

        if (mainPanel != null)
        {
            mainPanel.SetActive(
                true
            );
        }


        // ==========================================
        // GAME OPTIONS
        // ==========================================

        if (gameOptionsPanel != null)
        {
            gameOptionsPanel.SetActive(
                false
            );
        }


        // ==========================================
        // CHARACTER CREATOR
        // ==========================================

        if (characterSetupPanel != null)
        {
            characterSetupPanel.SetActive(
                false
            );
        }


        // Character creator defaults to Male.
        //
        // IMPORTANT:
        // This does NOT modify the persistent
        // PlayerProfile.
        selectedGender = 0;


        RefreshGenderUI();

        RefreshSaveButtons();
    }


    // =====================================================
    // SAVE BUTTON STATE
    // =====================================================

    void RefreshSaveButtons()
    {
        bool hasSave =
            SaveSystem.SaveExists();


        if (continueButton != null)
        {
            continueButton.interactable =
                hasSave;
        }


        if (loadGameButton != null)
        {
            loadGameButton.interactable =
                hasSave;
        }


        Debug.Log(
            "SAVE EXISTS: " +
            hasSave
        );
    }


    // =====================================================
    // START / CONTINUE
    // =====================================================

    public void ContinueGame()
    {
        if (!SaveSystem.SaveExists())
        {
            Debug.LogWarning(
                "START: No saved game exists."
            );


            return;
        }


        LoadExistingGame();
    }


    // =====================================================
    // GAME BUTTON
    // =====================================================

    public void OpenGameOptions()
    {
        if (gameOptionsPanel != null)
        {
            gameOptionsPanel.SetActive(
                true
            );
        }


        RefreshSaveButtons();


        Debug.Log(
            "GAME OPTIONS OPENED."
        );
    }


    // =====================================================
    // CLOSE GAME OPTIONS
    // =====================================================

    public void CloseGameOptions()
    {
        if (gameOptionsPanel != null)
        {
            gameOptionsPanel.SetActive(
                false
            );
        }
    }


    // =====================================================
    // NEW GAME
    // =====================================================

    public void NewGame()
    {
        if (gameOptionsPanel != null)
        {
            gameOptionsPanel.SetActive(
                false
            );
        }


        if (mainPanel != null)
        {
            mainPanel.SetActive(
                false
            );
        }


        if (characterSetupPanel != null)
        {
            characterSetupPanel.SetActive(
                true
            );
        }


        // ==========================================
        // CLEAR NAME
        // ==========================================

        if (playerNameInput != null)
        {
            playerNameInput.text =
                "";
        }


        // ==========================================
        // NEW CHARACTER DEFAULT = MALE
        // ==========================================

        selectedGender = 0;


        RefreshGenderUI();


        Debug.Log(
            "NEW GAME CHARACTER SETUP OPENED."
        );
    }


    // =====================================================
    // LOAD GAME
    // =====================================================

    public void LoadGame()
    {
        if (!SaveSystem.SaveExists())
        {
            Debug.LogWarning(
                "LOAD GAME: No save file exists."
            );


            return;
        }


        LoadExistingGame();
    }


    // =====================================================
    // LOAD EXISTING GAME
    // =====================================================

    void LoadExistingGame()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
        {
            Debug.LogError(
                "Failed to load saved game."
            );


            return;
        }


        // =================================================
        // RESTORE PROFILE
        // =================================================

        string loadedName =
            data.playerName;


        int loadedGender =
            data.playerGender;


        if (PlayerProfile.Instance != null)
        {
            // ======================================
            // PROTECT OLD BROKEN SAVES
            //
            // If the old autosave erased the name,
            // but PlayerProfile is still alive from
            // the current session, preserve it.
            // ======================================

            if (string.IsNullOrWhiteSpace(
                    loadedName))
            {
                loadedName =
                    PlayerProfile.Instance
                        .GetPlayerName();


                loadedGender =
                    PlayerProfile.Instance
                        .playerGender;
            }


            loadedGender =
                Mathf.Clamp(
                    loadedGender,
                    0,
                    1
                );


            PlayerProfile.Instance
                .SetProfile(
                    loadedName,
                    loadedGender
                );


            Debug.Log(
                "[CONTINUE PROFILE] Name = " +
                loadedName +
                " | Gender = " +
                loadedGender
            );
        }


        // =================================================
        // FIND SAVED SCENE
        // =================================================

        string sceneToLoad =
            data.currentScene;


        if (string.IsNullOrWhiteSpace(
                sceneToLoad))
        {
            sceneToLoad =
                firstGameScene;
        }


        Debug.Log(
            "CONTINUE GAME"
        );


        Debug.Log(
            "Player: " +
            loadedName
        );


        Debug.Log(
            "Gender: " +
            loadedGender
        );


        Debug.Log(
            "Scene: " +
            sceneToLoad
        );


        // =================================================
        // ENTER GAME
        // =================================================

        SceneManager.LoadScene(
            sceneToLoad
        );
    }


    // =====================================================
    // SELECT MALE
    // =====================================================

    public void SelectMale()
    {
        selectedGender = 0;


        RefreshGenderUI();


        Debug.Log(
            "CHARACTER SELECTED: MALE"
        );
    }


    // =====================================================
    // SELECT FEMALE
    // =====================================================

    public void SelectFemale()
    {
        selectedGender = 1;


        RefreshGenderUI();


        Debug.Log(
            "CHARACTER SELECTED: FEMALE"
        );
    }


    // =====================================================
    // REFRESH CHARACTER CREATOR
    // =====================================================

    void RefreshGenderUI()
    {
        // =================================================
        // CHARACTER PREVIEW
        // =================================================

        if (characterPreview != null)
        {
            characterPreview.sprite =
                selectedGender == 0
                    ? malePreview
                    : femalePreview;


            characterPreview
                .preserveAspect =
                true;


            characterPreview.enabled =
                characterPreview.sprite != null;
        }


        // =================================================
        // MALE SELECTED
        // =================================================

        if (selectedGender == 0)
        {
            if (maleButton != null)
            {
                maleButton
                    .gameObject
                    .SetActive(
                        false
                    );
            }


            if (maleButtonPressed != null)
            {
                maleButtonPressed.SetActive(
                    true
                );
            }


            if (femaleButton != null)
            {
                femaleButton
                    .gameObject
                    .SetActive(
                        true
                    );


                femaleButton.interactable =
                    true;
            }


            if (femaleButtonPressed != null)
            {
                femaleButtonPressed.SetActive(
                    false
                );
            }
        }


        // =================================================
        // FEMALE SELECTED
        // =================================================

        else
        {
            if (maleButton != null)
            {
                maleButton
                    .gameObject
                    .SetActive(
                        true
                    );


                maleButton.interactable =
                    true;
            }


            if (maleButtonPressed != null)
            {
                maleButtonPressed.SetActive(
                    false
                );
            }


            if (femaleButton != null)
            {
                femaleButton
                    .gameObject
                    .SetActive(
                        false
                    );
            }


            if (femaleButtonPressed != null)
            {
                femaleButtonPressed.SetActive(
                    true
                );
            }
        }
    }


    // =====================================================
    // START NEW GAME
    // =====================================================

    public void StartNewGame()
    {
        // =================================================
        // CHECK INPUT
        // =================================================

        if (playerNameInput == null)
        {
            Debug.LogError(
                "Player Name Input is missing."
            );


            return;
        }


        string enteredName =
            playerNameInput
                .text
                .Trim();


        // =================================================
        // REQUIRE NAME
        // =================================================

        if (string.IsNullOrWhiteSpace(
                enteredName))
        {
            Debug.LogWarning(
                "Please enter your name."
            );


            return;
        }


        // =================================================
        // DELETE OLD GAME
        // =================================================

        SaveSystem.DeleteSaveFile();


        // =================================================
        // CREATE GLOBAL PROFILE
        // =================================================

        if (PlayerProfile.Instance != null)
        {
            PlayerProfile.Instance
                .SetProfile(
                    enteredName,
                    selectedGender
                );
        }


        // =================================================
        // CREATE FRESH SAVE
        // =================================================

        GameData newData =
            new GameData();


        newData.playerName =
            enteredName;


        newData.playerGender =
            selectedGender;


        newData.currentScene =
            firstGameScene;


        // =================================================
        // IMPORTANT
        //
        // We are currently inside MainMenu.
        //
        // false prevents SaveSystem from replacing:
        //
        // currentScene = Poblacion
        //
        // with:
        //
        // currentScene = MainMenu
        // =================================================

        SaveSystem.SaveGame(
            newData,
            false
        );


        Debug.Log(
            "NEW GAME CREATED."
        );


        Debug.Log(
            "[NEW PROFILE] Name = " +
            enteredName +
            " | Gender = " +
            selectedGender
        );


        // =================================================
        // ENTER FIRST GAME SCENE
        // =================================================

        SceneManager.LoadScene(
            firstGameScene
        );
    }


    // =====================================================
    // BACK
    // =====================================================

    public void BackToMainMenu()
    {
        if (characterSetupPanel != null)
        {
            characterSetupPanel.SetActive(
                false
            );
        }


        if (mainPanel != null)
        {
            mainPanel.SetActive(
                true
            );
        }


        if (gameOptionsPanel != null)
        {
            gameOptionsPanel.SetActive(
                false
            );
        }


        RefreshSaveButtons();


        Debug.Log(
            "RETURNED TO MAIN MENU."
        );
    }
}