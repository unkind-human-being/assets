using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProfileUI : MonoBehaviour
{
    // =====================================================
    // UI
    // =====================================================

    [Header("Player Profile UI")]

    [Tooltip("Image that displays the Male/Female player portrait.")]
    public Image profileImage;

    [Tooltip("Text that displays the player's chosen name.")]
    public TMP_Text playerNameText;


    // =====================================================
    // ENABLE
    // =====================================================

    void OnEnable()
    {
        RefreshProfileUI();
    }


    // =====================================================
    // REFRESH
    // =====================================================

    public void RefreshProfileUI()
    {
        // ==========================================
        // GLOBAL PLAYER PROFILE
        // ==========================================

        if (PlayerProfile.Instance != null)
        {
            // ------------------------------
            // PLAYER NAME
            // ------------------------------

            if (playerNameText != null)
            {
                playerNameText.text =
                    PlayerProfile.Instance.GetPlayerName();
            }


            // ------------------------------
            // PLAYER PORTRAIT
            // ------------------------------

            if (profileImage != null)
            {
                Sprite portrait =
                    PlayerProfile.Instance.GetDialoguePortrait();


                profileImage.sprite =
                    portrait;


                profileImage.enabled =
                    portrait != null;


                profileImage.preserveAspect =
                    true;
            }


            Debug.Log(
                "[PLAYER PROFILE UI] Name: " +
                PlayerProfile.Instance.GetPlayerName() +
                " | Gender: " +
                PlayerProfile.Instance.playerGender
            );


            return;
        }


        // ==========================================
        // FALLBACK NAME FROM SAVE
        //
        // Mostly useful while testing Poblacion
        // directly from the Editor.
        // ==========================================

        GameData data =
            SaveSystem.LoadGame();


        if (data != null)
        {
            if (playerNameText != null)
            {
                playerNameText.text =
                    string.IsNullOrWhiteSpace(data.playerName)
                        ? "Player"
                        : data.playerName;
            }


            Debug.Log(
                "[PLAYER PROFILE UI] Loaded name from save."
            );


            return;
        }


        // ==========================================
        // FINAL FALLBACK
        // ==========================================

        if (playerNameText != null)
        {
            playerNameText.text =
                "Player";
        }
    }
}