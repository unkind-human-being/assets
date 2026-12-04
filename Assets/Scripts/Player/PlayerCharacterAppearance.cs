using UnityEngine;

public class PlayerCharacterAppearance : MonoBehaviour
{
    // =====================================================
    // COMPONENTS
    // =====================================================

    [Header("Player Components")]

    public Animator animator;

    public SpriteRenderer spriteRenderer;


    // =====================================================
    // MALE
    // =====================================================

    [Header("Male Character")]

    public RuntimeAnimatorController maleAnimatorController;

    public Sprite maleDefaultSprite;


    // =====================================================
    // FEMALE
    // =====================================================

    [Header("Female Character")]

    public RuntimeAnimatorController femaleAnimatorController;

    public Sprite femaleDefaultSprite;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }


        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }


        ApplySavedCharacter();
    }


    // =====================================================
    // APPLY SAVED CHARACTER
    // =====================================================

    void ApplySavedCharacter()
    {
        int gender = 0;


        // ==========================================
        // FIRST OPTION:
        // PLAYER PROFILE FROM MAIN MENU
        // ==========================================

        if (PlayerProfile.Instance != null)
        {
            gender =
                PlayerProfile.Instance.playerGender;


            Debug.Log(
                "[PLAYER] Gender loaded from PlayerProfile: " +
                gender
            );
        }


        // ==========================================
        // BACKUP:
        // LOAD FROM SAVE FILE
        //
        // Important when testing Poblacion directly
        // or when continuing from another session.
        // ==========================================

        else
        {
            GameData data =
                SaveSystem.LoadGame();


            if (data != null)
            {
                gender =
                    data.playerGender;


                Debug.Log(
                    "[PLAYER] Gender loaded from save: " +
                    gender
                );
            }
        }


        // ==========================================
        // APPLY
        // ==========================================

        SetCharacterGender(
            gender
        );
    }


    // =====================================================
    // SET CHARACTER
    //
    // 0 = Male
    // 1 = Female
    // =====================================================

    public void SetCharacterGender(
        int gender)
    {
        // ==========================================
        // MALE
        // ==========================================

        if (gender == 0)
        {
            if (animator != null &&
                maleAnimatorController != null)
            {
                animator.runtimeAnimatorController =
                    maleAnimatorController;
            }


            if (spriteRenderer != null &&
                maleDefaultSprite != null)
            {
                spriteRenderer.sprite =
                    maleDefaultSprite;
            }


            Debug.Log(
                "[PLAYER] Male character applied."
            );
        }


        // ==========================================
        // FEMALE
        // ==========================================

        else
        {
            if (animator != null &&
                femaleAnimatorController != null)
            {
                animator.runtimeAnimatorController =
                    femaleAnimatorController;
            }


            if (spriteRenderer != null &&
                femaleDefaultSprite != null)
            {
                spriteRenderer.sprite =
                    femaleDefaultSprite;
            }


            Debug.Log(
                "[PLAYER] Female character applied."
            );
        }
    }
}