using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    // =====================================================
    // SAVE FILE PATH
    // =====================================================

    private static string SaveFilePath
    {
        get
        {
            return Path.Combine(
                Application.persistentDataPath,
                "savegame.json"
            );
        }
    }


    // =====================================================
    // SAVE
    // =====================================================

    public static void SaveGame(
        GameData data
    )
    {
        if (data == null)
            return;


        // Save the current scene.
        data.currentScene =
            SceneManager.GetActiveScene().name;


        string json =
            JsonUtility.ToJson(
                data,
                true
            );


        File.WriteAllText(
            SaveFilePath,
            json
        );


        Debug.Log(
            "Game Saved at: " +
            SaveFilePath
        );
    }


    // =====================================================
    // SAVE WITHOUT CHANGING CURRENT SCENE
    //
    // Useful for creating a NEW GAME from MainMenu.
    // Example:
    //
    // data.currentScene = "Poblacion";
    // SaveSystem.SaveGame(data, false);
    // =====================================================

    public static void SaveGame(
        GameData data,
        bool updateCurrentScene
    )
    {
        if (data == null)
            return;


        if (updateCurrentScene)
        {
            data.currentScene =
                SceneManager.GetActiveScene().name;
        }


        string json =
            JsonUtility.ToJson(
                data,
                true
            );


        File.WriteAllText(
            SaveFilePath,
            json
        );


        Debug.Log(
            "Game Saved at: " +
            SaveFilePath
        );
    }


    // =====================================================
    // LOAD
    // =====================================================

    public static GameData LoadGame()
    {
        if (!File.Exists(
                SaveFilePath
            ))
        {
            Debug.Log(
                "No save file found."
            );


            return null;
        }


        string json =
            File.ReadAllText(
                SaveFilePath
            );


        GameData data =
            JsonUtility.FromJson<GameData>(
                json
            );


        Debug.Log(
            "Game Loaded."
        );


        return data;
    }


    // =====================================================
    // CHECK SAVE
    // =====================================================

    public static bool HasSaveFile()
    {
        return File.Exists(
            SaveFilePath
        );
    }


    // =====================================================
    // SAVE EXISTS
    //
    // This is used by MainMenuController.
    // =====================================================

    public static bool SaveExists()
    {
        return File.Exists(
            SaveFilePath
        );
    }


    // =====================================================
    // DELETE SAVE
    // =====================================================

    public static void DeleteSaveFile()
    {
        if (!File.Exists(
                SaveFilePath
            ))
        {
            Debug.Log(
                "No save file to delete."
            );


            return;
        }


        File.Delete(
            SaveFilePath
        );


        Debug.Log(
            "Save file deleted."
        );
    }
}