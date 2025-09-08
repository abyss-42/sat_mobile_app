using UnityEngine;
using System.IO;

[System.Serializable]
public class AvatarStateData
{
    public string currentAvatarUrl;
}

public static class AvatarStateManager
{
    private static string filePath => Path.Combine(Application.persistentDataPath, "avatar_state.json");

    public static string CurrentAvatarURL = "https://metaperson.avatarsdk.com/avatars/c458d7cf-0a98-4dbb-9519-74c367ff2fcd/model.glb";

    public static void Save()
    {
        AvatarStateData data = new AvatarStateData { currentAvatarUrl = CurrentAvatarURL };
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(filePath, json);
        Debug.Log("Saved avatar state to: " + filePath);
    }

    public static void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            AvatarStateData data = JsonUtility.FromJson<AvatarStateData>(json);
            CurrentAvatarURL = data.currentAvatarUrl;
            Debug.Log("Loaded avatar state: " + CurrentAvatarURL);
        }
        else
        {
            Debug.Log("Avatar state file not found. Using default.");
        }
    }
}
