using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    public static NPC ActiveNPC;


    // =====================================================
    // DIALOGUE DATA
    // =====================================================

    [Header("Dialogue Data")]
    public NPCdialog dialogData;


    // =====================================================
    // INTERACTION
    // =====================================================

    [Header("Interaction")]
    public bool allowManualInteraction = true;


    // =====================================================
    // NPC DIALOGUE UI
    // =====================================================

    [Header("NPC Dialogue UI")]

    public GameObject npcDialogPanel;
    public TMP_Text npcDialogText;
    public TMP_Text npcNameText;
    public Image npcPortraitImage;


    // =====================================================
    // PLAYER DIALOGUE UI
    // =====================================================

    [Header("Player Dialogue UI")]

    public GameObject playerDialogPanel;
    public TMP_Text playerDialogText;
    public TMP_Text playerNameText;
    public Image playerPortraitImage;


    // =====================================================
    // PLAYER FALLBACK INFO
    //
    // These are only used if PlayerProfile
    // cannot be found.
    // =====================================================

    [Header("Player Fallback Info")]

    public string playerName = "Player";

    public Sprite playerPortrait;


    // =====================================================
    // RUNTIME PLAYER IDENTITY
    // =====================================================

    private string runtimePlayerName = "Player";

    private Sprite runtimePlayerPortrait;

    private int runtimePlayerGender = 0;


    // =====================================================
    // CANCEL
    // =====================================================

    [Header("Cancel Dialogue")]

    public string cancelMessage = "Nevermind.";

    public float cancelMessageDuration = 1.2f;


    // =====================================================
    // OPTIONAL QUIZ
    // =====================================================

    [Header("Optional Quiz")]

    public QuizManager quizManager;


    // =====================================================
    // DIALOGUE STATE
    // =====================================================

    private int dialogIndex;

    private bool isTyping;

    private bool isDialogActive;

    private bool isBlockedDialogue;

    private bool isCancelling;

    private TMP_Text currentTextBox;

    private string currentFullText;


    // =====================================================
    // SCRIPTED DIALOGUE
    // =====================================================

    private bool isScriptedDialogue;

    private NPCdialog originalDialogData;


    // =====================================================
    // OPTIONAL CHAPTER 2 - LEPA CARVER BRIDGE
    // =====================================================

    private LepaCarverChapter2 lepaCarverChapter2;

    // =====================================================
    // OPTIONAL CHAPTER 3 - fILEMONE
    // =====================================================

    private FilemonChapter3 filemonChapter3;

    // =====================================================
    // OPTIONAL CHAPTER 4 - GAbbangg
    // =====================================================

    private GabbangGuideChapter4 gabbangGuideChapter4;

    // =====================================================
    // OPTIONAL CHAPTER 5 - Weaver
    // =====================================================

    private WeaverChapter5 weaverChapter5;

    // =====================================================
    // PUBLIC STATUS
    // =====================================================

    public bool IsDialogActive
    {
        get
        {
            return isDialogActive;
        }
    }


    public bool DialogueCompletedOnce
    {
        get;
        private set;
    }


    public NPCdialog LastCompletedDialogue
    {
        get;
        private set;
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(false);
        }


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(false);
        }


        // ==========================================
        // CHAPTER 2 - LEPA CARVER
        // ==========================================

        lepaCarverChapter2 =
            GetComponent<LepaCarverChapter2>();


        // ==========================================
        // CHAPTER 3 - FILEMON
        // ==========================================

        filemonChapter3 =
            GetComponent<FilemonChapter3>();


        gabbangGuideChapter4 =
            GetComponent<GabbangGuideChapter4>();

        weaverChapter5 =
            GetComponent<WeaverChapter5>();


        // ==========================================
        // PLAYER IDENTITY
        // ==========================================

        RefreshPlayerIdentity();
    }


    // =====================================================
    // REFRESH PLAYER IDENTITY
    //
    // GLOBAL PlayerProfile is now the main source.
    // =====================================================

    void RefreshPlayerIdentity()
    {
        // ==========================================
        // GLOBAL PLAYER PROFILE
        // ==========================================

        if (PlayerProfile.Instance != null)
        {
            // ------------------------------
            // NAME
            // ------------------------------

            runtimePlayerName =
                PlayerProfile.Instance.GetPlayerName();


            // ------------------------------
            // GENDER
            // ------------------------------

            runtimePlayerGender =
                PlayerProfile.Instance.playerGender;


            // ------------------------------
            // PORTRAIT
            // ------------------------------

            runtimePlayerPortrait =
                PlayerProfile.Instance.GetDialoguePortrait();


            // If global portrait was forgotten
            // in the Inspector, use fallback.
            if (runtimePlayerPortrait == null)
            {
                runtimePlayerPortrait =
                    playerPortrait;
            }


            Debug.Log(
                "[DIALOGUE PLAYER] GLOBAL PROFILE → " +
                runtimePlayerName +
                " | Gender: " +
                runtimePlayerGender
            );


            return;
        }


        // ==========================================
        // BACKUP:
        // LOAD NAME/GENDER FROM SAVE
        //
        // Mainly useful when testing Poblacion
        // directly without going through MainMenu.
        // ==========================================

        GameData data =
            SaveSystem.LoadGame();


        if (data != null)
        {
            if (!string.IsNullOrWhiteSpace(
                    data.playerName))
            {
                runtimePlayerName =
                    data.playerName;
            }
            else
            {
                runtimePlayerName =
                    string.IsNullOrWhiteSpace(
                        playerName)
                    ? "Player"
                    : playerName;
            }


            runtimePlayerGender =
                data.playerGender;


            // Sprites are not stored in GameData,
            // so use Inspector fallback here.
            runtimePlayerPortrait =
                playerPortrait;


            Debug.Log(
                "[DIALOGUE PLAYER] SAVE FALLBACK → " +
                runtimePlayerName +
                " | Gender: " +
                runtimePlayerGender
            );


            return;
        }


        // ==========================================
        // FINAL FALLBACK
        // ==========================================

        runtimePlayerName =
            string.IsNullOrWhiteSpace(
                playerName)
            ? "Player"
            : playerName;


        runtimePlayerGender = 0;

        runtimePlayerPortrait =
            playerPortrait;


        Debug.Log(
            "[DIALOGUE PLAYER] Using fallback player identity."
        );
    }


    // =====================================================
    // CAN INTERACT
    // =====================================================

    public bool CanInteract()
    {
        return allowManualInteraction &&
               !isDialogActive &&
               !isCancelling;
    }


    // =====================================================
    // NORMAL INTERACTION
    // =====================================================

    public void Interact()
    {
        if (isCancelling)
            return;


        // =================================================
        // CHAPTER 2 - LEPA CARVER
        // =================================================

        if (!isDialogActive &&
            lepaCarverChapter2 != null)
        {
            bool handled =
                lepaCarverChapter2
                    .HandleInteraction();


            // Already met Lepa Carver.
            // Choice panel was opened.
            if (handled)
            {
                return;
            }
        }


        // =================================================
        // CHAPTER 3 - FILEMON
        // =================================================

        if (!isDialogActive &&
            filemonChapter3 != null)
        {
            bool handled =
                filemonChapter3
                    .HandleInteraction();


            // Already met Filemon.
            // Chapter 3 choice panel was opened.
            if (handled)
            {
                return;
            }
        }

        // ==========================================
        // CHAPTER 4 - GABBANG
        // ==========================================

        if (!isDialogActive &&
            gabbangGuideChapter4 != null)
        {
            if (gabbangGuideChapter4
                .HandleInteraction())
            {
                return;
            }
        }

        // ==========================================
        // CHAPTER 5 - WEAVER
        // ==========================================

        if (!isDialogActive &&
            weaverChapter5 != null)
        {
            if (weaverChapter5
                .HandleInteraction())
            {
                return;
            }
        }


        // =================================================
        // DIALOGUE REQUIRED AFTER SPECIAL HANDLERS
        // =================================================

        if (dialogData == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " has no dialogue assigned."
            );

            return;
        }


        // =================================================
        // START NORMAL CONVERSATION
        // =================================================

        if (!isDialogActive)
        {
            if (!allowManualInteraction)
                return;


            if (PauseController.IsGamePaused)
                return;


            StartDialog(false);

            return;
        }


        // =================================================
        // BLOCKED DIALOGUE
        // =================================================

        if (isBlockedDialogue)
        {
            CloseDialogueWithoutCompleting();

            return;
        }


        // =================================================
        // NEXT LINE
        // =================================================

        NextLine();
    }


    // =====================================================
    // SCRIPTED DIALOGUE
    // =====================================================

    public void PlayScriptedDialogue(
        NPCdialog scriptedDialogue)
    {
        if (scriptedDialogue == null)
        {
            Debug.LogWarning(
                "Scripted dialogue is missing."
            );

            return;
        }


        if (isDialogActive)
            return;


        originalDialogData =
            dialogData;


        dialogData =
            scriptedDialogue;


        isScriptedDialogue =
            true;


        StartDialog(true);
    }


    // =====================================================
    // START DIALOGUE
    // =====================================================

    void StartDialog(
        bool bypassQuestCheck)
    {
        // Always refresh before conversation.
        // This guarantees correct Name + Gender portrait.
        RefreshPlayerIdentity();


        isBlockedDialogue =
            false;


        isCancelling =
            false;


        // ==========================================
        // QUEST CHECK
        // ==========================================

        if (!bypassQuestCheck &&
            QuestManager.Instance != null)
        {
            if (!QuestManager.Instance
                .CanTalkToNPC(
                    dialogData.npcId))
            {
                StartBlockedDialog(
                    QuestManager.Instance
                        .GetBlockedMessage(
                            dialogData.npcId
                        )
                );


                return;
            }
        }


        // ==========================================
        // CHECK DIALOGUE DATA
        // ==========================================

        if (dialogData.dialogLines == null ||
            dialogData.dialogLines.Length == 0)
        {
            return;
        }


        isDialogActive =
            true;


        ActiveNPC =
            this;


        dialogIndex =
            0;


        PauseController.SetPause(true);


        ShowCurrentLine();
    }


    // =====================================================
    // SHOW CURRENT LINE
    // =====================================================

    void ShowCurrentLine()
    {
        StopAllCoroutines();


        isTyping =
            false;


        // ==========================================
        // HIDE BOTH PANELS FIRST
        // ==========================================

        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(false);
        }


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(false);
        }


        // ==========================================
        // WHO IS SPEAKING?
        // ==========================================

        bool playerIsSpeaking = false;


        if (dialogData.playerLines != null &&
            dialogData.playerLines.Length > dialogIndex)
        {
            playerIsSpeaking =
                dialogData.playerLines[
                    dialogIndex
                ];
        }


        // ==========================================
        // PLAY DIALOGUE POP SOUND
        // ==========================================

        if (GameAudioManager.Instance != null)
        {
            if (playerIsSpeaking)
            {
                GameAudioManager.Instance
                    .PlayPlayerDialoguePop();
            }
            else
            {
                GameAudioManager.Instance
                    .PlayNPCDialoguePop();
            }
        }


        // =================================================
        // PLAYER SPEAKING
        // =================================================

        if (playerIsSpeaking)
        {
            if (playerDialogPanel != null)
            {
                playerDialogPanel.SetActive(true);
            }


            // ======================================
            // PLAYER NAME
            // ======================================

            if (playerNameText != null)
            {
                playerNameText.SetText(
                    runtimePlayerName
                );
            }


            // ======================================
            // GLOBAL MALE/FEMALE PORTRAIT
            // ======================================

            if (playerPortraitImage != null)
            {
                playerPortraitImage.sprite =
                    runtimePlayerPortrait;


                playerPortraitImage.enabled =
                    runtimePlayerPortrait != null;
            }


            currentTextBox =
                playerDialogText;
        }


        // =================================================
        // NPC SPEAKING
        // =================================================

        else
        {
            if (npcDialogPanel != null)
            {
                npcDialogPanel.SetActive(true);
            }


            // ======================================
            // DEFAULT NPC
            // ======================================

            string speakerName =
                dialogData.npcName;


            Sprite speakerPortrait =
                dialogData.npcPortrait;


            // ======================================
            // OPTIONAL DIFFERENT NPC SPEAKER NAME
            // ======================================

            if (dialogData.speakerNames != null &&
                dialogData.speakerNames.Length >
                dialogIndex &&
                !string.IsNullOrWhiteSpace(
                    dialogData.speakerNames[
                        dialogIndex
                    ]))
            {
                speakerName =
                    dialogData.speakerNames[
                        dialogIndex
                    ];
            }


            // ======================================
            // OPTIONAL DIFFERENT NPC PORTRAIT
            // ======================================

            if (dialogData.speakerPortraits != null &&
                dialogData.speakerPortraits.Length >
                dialogIndex &&
                dialogData.speakerPortraits[
                    dialogIndex
                ] != null)
            {
                speakerPortrait =
                    dialogData.speakerPortraits[
                        dialogIndex
                    ];
            }


            if (npcNameText != null)
            {
                npcNameText.SetText(
                    speakerName
                );
            }


            if (npcPortraitImage != null)
            {
                npcPortraitImage.sprite =
                    speakerPortrait;


                npcPortraitImage.enabled =
                    speakerPortrait != null;
            }


            currentTextBox =
                npcDialogText;
        }


        // ==========================================
        // CURRENT LINE
        // ==========================================

        currentFullText =
            dialogData.dialogLines[
                dialogIndex
            ];


        StartCoroutine(
            TypeLine()
        );
    }


    // =====================================================
    // TYPEWRITER
    // =====================================================

    IEnumerator TypeLine()
    {
        isTyping =
            true;


        if (currentTextBox == null)
        {
            isTyping = false;

            yield break;
        }


        currentTextBox.SetText("");


        foreach (char letter in
                 currentFullText)
        {
            currentTextBox.text +=
                letter;


            yield return
                new WaitForSecondsRealtime(
                    dialogData.typingSpeed
                );
        }


        isTyping =
            false;


        // ==========================================
        // AUTO PROGRESS
        // ==========================================

        if (dialogData.autoProgressLines != null &&
            dialogData.autoProgressLines.Length >
            dialogIndex &&
            dialogData.autoProgressLines[
                dialogIndex
            ])
        {
            yield return
                new WaitForSecondsRealtime(
                    dialogData.autoProgressDelay
                );


            NextLine();
        }
    }


    // =====================================================
    // NEXT LINE
    // =====================================================

    void NextLine()
    {
        // ==========================================
        // FINISH CURRENT TYPEWRITER
        // ==========================================

        if (isTyping)
        {
            StopAllCoroutines();


            if (currentTextBox != null)
            {
                currentTextBox.SetText(
                    currentFullText
                );
            }


            isTyping =
                false;


            return;
        }


        // ==========================================
        // NEXT LINE
        // ==========================================

        dialogIndex++;


        if (dialogIndex <
            dialogData.dialogLines.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            CompleteConversation();
        }
    }


    // =====================================================
    // BLOCKED DIALOGUE
    // =====================================================

    void StartBlockedDialog(
        string message)
    {
        isDialogActive =
            true;


        isBlockedDialogue =
            true;


        ActiveNPC =
            this;


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(false);
        }


        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(true);
        }


        if (npcNameText != null)
        {
            npcNameText.SetText(
                dialogData.npcName
            );
        }


        if (npcPortraitImage != null)
        {
            npcPortraitImage.sprite =
                dialogData.npcPortrait;


            npcPortraitImage.enabled =
                dialogData.npcPortrait != null;
        }


        if (npcDialogText != null)
        {
            npcDialogText.SetText(
                message
            );
        }


        PauseController.SetPause(true);
    }


    // =====================================================
    // CANCEL CONVERSATION
    // =====================================================

    public void CancelConversation()
    {
        if (!isDialogActive)
            return;


        if (isCancelling)
            return;


        if (isBlockedDialogue)
        {
            CloseDialogueWithoutCompleting();

            return;
        }


        StopAllCoroutines();


        isTyping =
            false;


        isCancelling =
            true;


        // ==========================================
        // REFRESH PROFILE BEFORE CANCEL LINE
        // ==========================================

        RefreshPlayerIdentity();


        // ==========================================
        // SHOW PLAYER PANEL
        // ==========================================

        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(false);
        }


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(true);
        }


        // ==========================================
        // PLAYER NAME
        // ==========================================

        if (playerNameText != null)
        {
            playerNameText.SetText(
                runtimePlayerName
            );
        }


        // ==========================================
        // PLAYER PORTRAIT
        // ==========================================

        if (playerPortraitImage != null)
        {
            playerPortraitImage.sprite =
                runtimePlayerPortrait;


            playerPortraitImage.enabled =
                runtimePlayerPortrait != null;
        }


        if (playerDialogText != null)
        {
            playerDialogText.SetText(
                cancelMessage
            );
        }


        StartCoroutine(
            CloseAfterCancel()
        );
    }


    // =====================================================
    // CLOSE AFTER CANCEL
    // =====================================================

    IEnumerator CloseAfterCancel()
    {
        yield return
            new WaitForSecondsRealtime(
                cancelMessageDuration
            );


        CloseDialogueWithoutCompleting();
    }


    // =====================================================
    // FULL CONVERSATION COMPLETE
    // =====================================================

    void CompleteConversation()
    {
        StopAllCoroutines();


        // ==========================================
        // REMEMBER COMPLETED DIALOGUE
        // ==========================================

        NPCdialog completedDialogue =
            dialogData;


        LastCompletedDialogue =
            completedDialogue;


        DialogueCompletedOnce =
            true;


        bool wasScripted =
            isScriptedDialogue;


        // ==========================================
        // CLOSE PANELS
        // ==========================================

        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(false);
        }


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(false);
        }


        isTyping =
            false;


        isDialogActive =
            false;


        isCancelling =
            false;


        isBlockedDialogue =
            false;


        ActiveNPC =
            null;


        PauseController.SetPause(false);


        // ==========================================
        // SCRIPTED DIALOGUE
        // ==========================================

        if (wasScripted)
        {
            RestoreNormalDialogue();
        }


        // ==========================================
        // NORMAL NPC DIALOGUE
        // ==========================================

        else
        {
            OnDialogueComplete();
        }
    }


    // =====================================================
    // CLOSE WITHOUT COMPLETING
    // =====================================================

    void CloseDialogueWithoutCompleting()
    {
        StopAllCoroutines();


        if (npcDialogPanel != null)
        {
            npcDialogPanel.SetActive(false);
        }


        if (playerDialogPanel != null)
        {
            playerDialogPanel.SetActive(false);
        }


        isTyping =
            false;


        isDialogActive =
            false;


        isBlockedDialogue =
            false;


        isCancelling =
            false;


        ActiveNPC =
            null;


        PauseController.SetPause(false);


        if (isScriptedDialogue)
        {
            RestoreNormalDialogue();
        }
    }


    // =====================================================
    // RESTORE NORMAL NPC DIALOGUE
    // =====================================================

    void RestoreNormalDialogue()
    {
        if (originalDialogData != null)
        {
            dialogData =
                originalDialogData;
        }


        originalDialogData =
            null;


        isScriptedDialogue =
            false;
    }


    // =====================================================
    // QUEST
    // =====================================================

    void OnDialogueComplete()
    {
        if (dialogData == null)
            return;


        if (QuestManager.Instance == null)
        {
            Debug.LogWarning(
                "QuestManager is missing in the scene."
            );


            return;
        }


        QuestManager.Instance
            .CompleteNPCStep(
                dialogData.npcId
            );


        // ==========================================
        // LEGACY LOCAL ELDER QUIZ
        // ==========================================

        if (dialogData.npcId ==
            "LocalElder")
        {
            if (quizManager != null)
            {
                quizManager.StartQuiz();
            }
        }
    }
}