
using UnityEngine;
using System.IO;

public class PlayerDatabase
{
    private readonly string filePath;

    public PlayerDatabase()
    {
        // Même dossier que le jeu : SharedDB à côté des deux projets
        // (C:\Users\pc\Wickfall et C:\Users\pc\Server.examen -> C:\Users\pc\SharedDB)
        string directory = Path.GetFullPath(Path.Combine(
            Application.dataPath, "..", "..", "SharedDB"));

        Directory.CreateDirectory(directory);

        filePath = Path.Combine(
            directory,
            "playerData.json"
        );
        Debug.Log("DATABASE FILE PATH: " + filePath);
        Debug.Log("DATABASE FILE EXISTS: " + File.Exists(filePath));

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "{}");
            Debug.Log("Database created: " + filePath);
        }
    }

    public PlayerData GetPlayer()
    {
        return GetPlayer(false);
    }

    // silencieux = true : pas de messages (contrôle automatique toutes les 2 s)
    public PlayerData GetPlayer(bool silencieux)
    {
        try
        {
            if (!silencieux) Debug.Log("Reading database from: " + filePath);

            if (!File.Exists(filePath))
            {
                Debug.LogError("Database file does not exist!");
                return null;
            }

            string json = File.ReadAllText(filePath);

            if (!silencieux) Debug.Log("DATABASE CONTENT:\n" + json);

            if (string.IsNullOrWhiteSpace(json) || json == "{}")
            {
                if (!silencieux) Debug.LogError("Database file is empty.");
                return null;
            }

            PlayerData player = JsonUtility.FromJson<PlayerData>(json);

            if (player == null || string.IsNullOrEmpty(player.playerId))
            {
                if (!silencieux) Debug.LogError("Player data could not be loaded or playerId is missing.");
                return null;
            }

            if (!silencieux) Debug.Log("Player successfully loaded: " + player.playerId);

            return player;
        }
        catch (System.Exception e)
        {
            if (!silencieux) Debug.LogError("Database read error: " + e);
            return null;
        }
    }

    public bool SavePlayer(PlayerData player)
    {
        if (player == null || string.IsNullOrEmpty(player.playerId))
            return false;

        try
        {
            string json = JsonUtility.ToJson(player, true);

            File.WriteAllText(filePath, json);

            Debug.Log("DATABASE UPDATED:\n" + json);

            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Database write error: " + e.Message);
            return false;
        }
    }
}
