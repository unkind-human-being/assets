using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;


    void Start()
    {
        ActivateTab(0);
    }


    public void ActivateTab(int tabNo)
    {
        if (tabNo < 0 ||
            tabNo >= pages.Length)
        {
            return;
        }


        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);

            if (i < tabImages.Length &&
                tabImages[i] != null)
            {
                tabImages[i].color =
                    Color.grey;
            }
        }


        pages[tabNo].SetActive(true);


        if (tabNo < tabImages.Length &&
            tabImages[tabNo] != null)
        {
            tabImages[tabNo].color =
                Color.white;
        }
    }
}