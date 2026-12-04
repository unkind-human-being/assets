using System.Collections;
using UnityEngine;

public class WrenchPickup : MonoBehaviour
{
    // =====================================================
    // INVENTORY
    // =====================================================

    [Header("Inventory")]
    public string itemId = "wrench";


    // =====================================================
    // PICKUP
    // =====================================================

    [Header("Pickup")]
    public bool canPickup = false;


    // =====================================================
    // UI
    // =====================================================

    [Header("Reward UI")]
    public GameObject wrenchAcquiredPopup;

    public float popupDuration = 1.2f;


    // =====================================================
    // STATE
    // =====================================================

    private bool hasBeenCollected;

    private bool playerInside;


    public bool HasBeenCollected
    {
        get
        {
            return hasBeenCollected;
        }
    }


    public bool CanBeTaken
    {
        get
        {
            return
                canPickup &&
                !hasBeenCollected;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (wrenchAcquiredPopup != null)
        {
            wrenchAcquiredPopup.SetActive(false);
        }


        StartCoroutine(
            CheckSavedInventory()
        );
    }


    // =====================================================
    // CHECK SAVED INVENTORY
    // =====================================================

    IEnumerator CheckSavedInventory()
    {
        // Wait for AutoSaveManager /
        // InventoryManager to load.
        yield return null;
        yield return null;


        if (InventoryManager.Instance != null &&
            InventoryManager.Instance.HasItem(itemId))
        {
            RestoreCollectedState();
        }
    }


    // =====================================================
    // PLAYER ENTERS WRENCH AREA
    // =====================================================

    void OnTriggerEnter2D(
        Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;


        playerInside = true;


        Debug.Log(
            "[WRENCH] Player entered wrench area. " +
            "Can Take = " +
            CanBeTaken
        );


        if (CanBeTaken &&
            TakeButtonManager.Instance != null)
        {
            TakeButtonManager.Instance
                .ShowForWrench(this);
        }
    }


    // =====================================================
    // PLAYER LEAVES
    // =====================================================

    void OnTriggerExit2D(
        Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;


        playerInside = false;


        if (TakeButtonManager.Instance != null)
        {
            TakeButtonManager.Instance
                .HideForWrench(this);
        }


        Debug.Log(
            "[WRENCH] Player left wrench area."
        );
    }


    // =====================================================
    // ENABLE WRENCH
    // Called after:
    // "There it is. Take the wrench."
    // =====================================================

    public void EnablePickup()
    {
        if (hasBeenCollected)
            return;


        canPickup = true;


        Debug.Log(
            "Wrench can now be taken."
        );


        // IMPORTANT:
        //
        // Player might ALREADY be standing beside
        // the wrench when Old Man finishes talking.
        //
        // Therefore show Take immediately.
        if (playerInside &&
            TakeButtonManager.Instance != null)
        {
            TakeButtonManager.Instance
                .ShowForWrench(this);
        }
    }


    // =====================================================
    // TAKE WRENCH
    // =====================================================

    public void TakeWrench()
    {
        if (!CanBeTaken)
            return;


        hasBeenCollected = true;

        canPickup = false;


        Debug.Log(
            "WRENCH ACQUIRED"
        );


        // ==========================================
        // HIDE TAKE BUTTON
        // ==========================================

        if (TakeButtonManager.Instance != null)
        {
            TakeButtonManager.Instance
                .HideForWrench(this);
        }


        // ==========================================
        // ADD TO INVENTORY
        // ==========================================

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance
                .AddItem(itemId);


            Debug.Log(
                "Wrench added to inventory."
            );
        }
        else
        {
            Debug.LogError(
                "InventoryManager not found!"
            );
        }


        // ==========================================
        // SHOW WRENCH ACQUIRED
        // ==========================================

        if (wrenchAcquiredPopup != null)
        {
            wrenchAcquiredPopup.SetActive(true);


            StartCoroutine(
                HidePopup()
            );
        }


        // ==========================================
        // REMOVE WRENCH FROM WORLD
        // ==========================================

        HideWorldWrench();
    }


    // =====================================================
    // HIDE WORLD OBJECT
    // =====================================================

    void HideWorldWrench()
    {
        SpriteRenderer sr =
            GetComponent<SpriteRenderer>();


        if (sr != null)
        {
            sr.enabled = false;
        }


        Collider2D col =
            GetComponent<Collider2D>();


        if (col != null)
        {
            col.enabled = false;
        }
    }


    // =====================================================
    // RESTORE FROM SAVE
    // =====================================================

    void RestoreCollectedState()
    {
        hasBeenCollected = true;

        canPickup = false;


        HideWorldWrench();


        Debug.Log(
            "Wrench already owned. Hiding world wrench."
        );
    }


    // =====================================================
    // POPUP
    // =====================================================

    IEnumerator HidePopup()
    {
        yield return
            new WaitForSecondsRealtime(
                popupDuration
            );


        if (wrenchAcquiredPopup != null)
        {
            wrenchAcquiredPopup.SetActive(false);
        }
    }
}