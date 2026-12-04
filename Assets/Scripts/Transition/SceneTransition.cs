using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Where will this portal go?")]
    public string targetSceneName;

    [Header("Where should player spawn in that scene?")]
    public string targetSpawnId;

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;

        if (other.CompareTag("Player"))
        {
            isLoading = true;
            TransitionData.targetSpawnId = targetSpawnId;
            SceneManager.LoadScene(targetSceneName);
        }
    }
}