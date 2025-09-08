using UnityEngine;

public static class UserIdManager
{
    private const string USER_ID_KEY = "user_id";

    public static string GetUserId()
    {
        if (!PlayerPrefs.HasKey(USER_ID_KEY))
        {
            string newId = System.Guid.NewGuid().ToString();
            PlayerPrefs.SetString(USER_ID_KEY, newId);
            PlayerPrefs.Save();
        }

        return PlayerPrefs.GetString(USER_ID_KEY);
    }
}
