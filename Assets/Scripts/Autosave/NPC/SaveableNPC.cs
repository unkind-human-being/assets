using UnityEngine;

public class SaveableNPC : MonoBehaviour
{
    [Header("Unique Save ID")]
    public string saveId;


    // ==========================================
    // CREATE SAVE DATA
    // ==========================================

    public NPCSaveData CreateSaveData()
    {
        NPCSaveData data =
            new NPCSaveData();

        data.id = saveId;

        data.x = transform.position.x;
        data.y = transform.position.y;
        data.z = transform.position.z;

        data.active =
            gameObject.activeSelf;


        Debug.Log(
            "[NPC SAVE] " +
            saveId +
            " -> " +
            transform.position
        );


        return data;
    }


    // ==========================================
    // LOAD SAVE DATA
    // ==========================================

    public void LoadSaveData(
        NPCSaveData data
    )
    {
        if (data == null)
            return;


        Vector3 savedPosition =
            new Vector3(
                data.x,
                data.y,
                data.z
            );


        transform.position =
            savedPosition;


        // Restore active state.
        gameObject.SetActive(
            data.active
        );


        Debug.Log(
            "[NPC LOAD] " +
            saveId +
            " -> " +
            savedPosition
        );
    }
}