using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;


    // =====================================================
    // ITEM DEFINITION
    // =====================================================

    [Serializable]
    public class InventoryItemDefinition
    {
        public string itemId;
        public string displayName;
        public Sprite icon;
    }


    // =====================================================
    // CATALOG
    // =====================================================

    [Header("Available Items")]
    public List<InventoryItemDefinition> itemCatalog =
        new List<InventoryItemDefinition>();


    // =====================================================
    // UI
    // =====================================================

    [Header("Inventory UI")]
    public Transform inventoryContent;

    public GameObject inventoryItemPrefab;


    // =====================================================
    // OWNED ITEMS
    // =====================================================

    [Header("Owned Item Ids")]

    [SerializeField]
    private List<string> ownedItemIds =
        new List<string>();


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        RefreshInventoryUI();
    }


    // =====================================================
    // ADD ITEM
    // =====================================================

    public void AddItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            return;


        // Already owned.
        if (ownedItemIds.Contains(itemId))
        {
            Debug.Log(
                "[INVENTORY] Already owns: " +
                itemId
            );

            return;
        }


        ownedItemIds.Add(itemId);


        Debug.Log(
            "[INVENTORY] ITEM ADDED: " +
            itemId
        );


        RefreshInventoryUI();


        // ==========================================
        // SAVE IMMEDIATELY
        // ==========================================

        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance.SaveGame();

            Debug.Log(
                "[INVENTORY] Saved immediately after pickup."
            );
        }
    }


    // =====================================================
    // HAS ITEM
    // =====================================================

    public bool HasItem(string itemId)
    {
        return ownedItemIds.Contains(itemId);
    }


    // =====================================================
    // GET FOR SAVE
    // =====================================================

    public List<string> GetOwnedItemIds()
    {
        return new List<string>(
            ownedItemIds
        );
    }


    // =====================================================
    // LOAD FROM SAVE
    // =====================================================

    public void ApplyLoadedItems(
        List<string> savedItems)
    {
        ownedItemIds.Clear();


        if (savedItems != null)
        {
            foreach (string itemId in savedItems)
            {
                if (string.IsNullOrWhiteSpace(itemId))
                    continue;


                if (!ownedItemIds.Contains(itemId))
                {
                    ownedItemIds.Add(itemId);
                }
            }
        }


        Debug.Log(
            "[INVENTORY] Loaded " +
            ownedItemIds.Count +
            " item(s)."
        );


        RefreshInventoryUI();
    }


    // =====================================================
    // REFRESH INVENTORY UI
    // =====================================================

    public void RefreshInventoryUI()
    {
        if (inventoryContent == null)
        {
            Debug.LogError(
                "[INVENTORY] InventoryContent is missing."
            );

            return;
        }


        if (inventoryItemPrefab == null)
        {
            Debug.LogError(
                "[INVENTORY] InventoryItem prefab is missing."
            );

            return;
        }


        // ==========================================
        // DELETE OLD DISPLAYED SLOTS
        // ==========================================

        for (int i =
                 inventoryContent.childCount - 1;
             i >= 0;
             i--)
        {
            Destroy(
                inventoryContent
                    .GetChild(i)
                    .gameObject
            );
        }


        // ==========================================
        // CREATE SLOT FOR EVERY OWNED ITEM
        // ==========================================

        foreach (string itemId in ownedItemIds)
        {
            InventoryItemDefinition definition =
                FindDefinition(itemId);


            if (definition == null)
            {
                Debug.LogError(
                    "[INVENTORY] Catalog entry missing for: " +
                    itemId
                );

                continue;
            }


            GameObject itemObject =
                Instantiate(
                    inventoryItemPrefab,
                    inventoryContent
                );


            itemObject.SetActive(true);


            // ======================================
            // ICON
            // ======================================

            Transform iconTransform =
                itemObject.transform.Find("Icon");


            if (iconTransform != null)
            {
                Image iconImage =
                    iconTransform.GetComponent<Image>();


                if (iconImage != null)
                {
                    iconImage.sprite =
                        definition.icon;

                    iconImage.preserveAspect =
                        true;
                }
            }


            // ======================================
            // ITEM NAME
            // ======================================

            Transform nameTransform =
                itemObject.transform.Find("ItemName");


            if (nameTransform != null)
            {
                TMP_Text nameText =
                    nameTransform.GetComponent<TMP_Text>();


                if (nameText != null)
                {
                    nameText.text =
                        definition.displayName;
                }
            }


            Debug.Log(
                "[INVENTORY UI] Displayed: " +
                definition.displayName
            );
        }
    }


    // =====================================================
    // FIND ITEM DEFINITION
    // =====================================================

    InventoryItemDefinition FindDefinition(
        string itemId)
    {
        foreach (
            InventoryItemDefinition item
            in itemCatalog)
        {
            if (item.itemId == itemId)
            {
                return item;
            }
        }


        return null;
    }
}