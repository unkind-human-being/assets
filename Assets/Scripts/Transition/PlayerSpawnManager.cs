using System.Collections;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    private IEnumerator Start()
    {
        // Wait 1 frame so other managers can finish loading first
        yield return null;

        if (!TransitionData.IsPortalTransition())
        {
            yield break;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("Player not found.");
            yield break;
        }

        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        foreach (SpawnPoint spawnPoint in spawnPoints)
        {
            if (spawnPoint.spawnId == TransitionData.targetSpawnId)
            {
                player.transform.position = spawnPoint.transform.position;

                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.position = spawnPoint.transform.position;
                }

                Debug.Log("Player spawned at: " + spawnPoint.spawnId);

                // Clear transition data after placing player
                TransitionData.Clear();

                yield break;
            }
        }

        Debug.LogWarning("No spawn point found with ID: " + TransitionData.targetSpawnId);
    }
}