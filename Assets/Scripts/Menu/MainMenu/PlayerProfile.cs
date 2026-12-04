using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    public static PlayerProfile Instance;


    // =====================================================
    // PLAYER PROFILE
    // =====================================================

    [Header("Player Profile")]

    public string playerName = "Player";

    [Tooltip("0 = Male, 1 = Female")]
    public int playerGender = 0;


    // =====================================================
    // GLOBAL DIALOGUE PORTRAITS
    // =====================================================

    [Header("Global Dialogue Portraits")]

    public Sprite maleDialoguePortrait;

    public Sprite femaleDialoguePortrait;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        // ==========================================
        // DESTROY DUPLICATES
        // ==========================================

        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }


        Instance = this;


        // ==========================================
        // IMPORTANT
        //
        // DontDestroyOnLoad works best when this
        // object is a ROOT GameObject.
        //
        // If accidentally parented to another
        // GameObject, detach it first.
        // ==========================================

        if (transform.parent != null)
        {
            transform.SetParent(null);
        }


        DontDestroyOnLoad(
            gameObject
        );


        Debug.Log(
            "[PLAYER PROFILE] Persistent profile created."
        );
    }


    // =====================================================
    // SET PROFILE
    // =====================================================

    public void SetProfile(
        string newName,
        int gender)
    {
        // ==========================================
        // NAME
        // ==========================================

        if (!string.IsNullOrWhiteSpace(
                newName))
        {
            playerName =
                newName.Trim();
        }
        else
        {
            playerName =
                "Player";
        }


        // ==========================================
        // GENDER
        //
        // 0 = Male
        // 1 = Female
        // ==========================================

        playerGender =
            Mathf.Clamp(
                gender,
                0,
                1
            );


        Debug.Log(
            "[PLAYER PROFILE] Name: " +
            playerName +
            " | Gender: " +
            playerGender
        );


        Sprite portrait =
            GetDialoguePortrait();


        Debug.Log(
            "[PLAYER PROFILE] Portrait: " +
            (
                portrait != null
                    ? portrait.name
                    : "NULL"
            )
        );
    }


    // =====================================================
    // GET PLAYER NAME
    // =====================================================

    public string GetPlayerName()
    {
        if (string.IsNullOrWhiteSpace(
                playerName))
        {
            return "Player";
        }


        return playerName;
    }


    // =====================================================
    // GET DIALOGUE PORTRAIT
    // =====================================================

    public Sprite GetDialoguePortrait()
    {
        // FEMALE
        if (playerGender == 1)
        {
            return femaleDialoguePortrait;
        }


        // MALE
        return maleDialoguePortrait;
    }


    // =====================================================
    // HELPERS
    // =====================================================

    public bool IsMale()
    {
        return playerGender == 0;
    }


    public bool IsFemale()
    {
        return playerGender == 1;
    }
}