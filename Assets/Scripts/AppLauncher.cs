using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
using UnityEngine.SceneManagement;

public class AppEntry : MonoBehaviour
{
    void Start()
    {
        // Android: Handling Launch After Click Notification
#if UNITY_ANDROID
        var notificationIntentData = AndroidNotificationCenter.GetLastNotificationIntent();
        if (notificationIntentData != null && notificationIntentData.Id != -1)
        {
            // If the user launches the app by clicking a notification and is redirected to the AR scene
            SceneManager.LoadScene("ArReminder");
            return;
        }
#endif

        // iOS 
        int fromReminder = PlayerPrefs.GetInt("FromReminder", 0);
        if (fromReminder == 1)
        {
            PlayerPrefs.SetInt("FromReminder", 0);
            PlayerPrefs.Save();
            SceneManager.LoadScene("ArReminder");
            return;
        }

        SceneManager.LoadScene("Home");
    }
}



