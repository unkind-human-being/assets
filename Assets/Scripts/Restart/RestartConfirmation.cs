using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartConfirmation : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject choicePanel; // ChoiceRorNR

    private void Start()
    {
        if (choicePanel != null)
            choicePanel.SetActive(false);
    }

    public void ShowRestartChoice()
    {
        choicePanel.SetActive(true);
        choicePanel.transform.SetAsLastSibling(); // bring to front
    }

    public void YesRestart()
    {
        string savePath = Path.Combine(Application.persistentDataPath, "savegame.json");

        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted. Restarting game.");
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NoCancel()
    {
        choicePanel.SetActive(false);
    }
}