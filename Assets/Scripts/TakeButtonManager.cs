using UnityEngine;
using UnityEngine.UI;

public class TakeButtonManager : MonoBehaviour
{
    public static TakeButtonManager Instance;


    // =====================================================
    // UI
    // =====================================================

    [Header("Take Button")]
    public GameObject takeButtonObject;

    public Button takeButton;


    // =====================================================
    // CURRENT ITEM
    // =====================================================

    private WrenchPickup currentWrench;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        Instance = this;


        if (takeButtonObject != null)
        {
            takeButtonObject.SetActive(false);
        }


        if (takeButton != null)
        {
            takeButton.onClick.AddListener(
                PressTake
            );
        }
    }


    // =====================================================
    // SHOW FOR WRENCH
    // =====================================================

    public void ShowForWrench(
        WrenchPickup wrench)
    {
        if (wrench == null)
            return;


        currentWrench = wrench;


        if (!wrench.CanBeTaken)
        {
            if (takeButtonObject != null)
            {
                takeButtonObject.SetActive(false);
            }

            return;
        }


        if (takeButtonObject != null)
        {
            takeButtonObject.SetActive(true);
        }


        Debug.Log(
            "[TAKE BUTTON] Wrench available."
        );
    }


    // =====================================================
    // HIDE
    // =====================================================

    public void HideForWrench(
        WrenchPickup wrench)
    {
        if (currentWrench != wrench)
            return;


        currentWrench = null;


        if (takeButtonObject != null)
        {
            takeButtonObject.SetActive(false);
        }
    }


    // =====================================================
    // PRESS TAKE
    // =====================================================

    void PressTake()
    {
        if (currentWrench == null)
            return;


        if (!currentWrench.CanBeTaken)
            return;


        WrenchPickup wrench =
            currentWrench;


        currentWrench = null;


        if (takeButtonObject != null)
        {
            takeButtonObject.SetActive(false);
        }


        wrench.TakeWrench();
    }
}