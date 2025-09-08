using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Notifications.Android;

public class NotificationHandler : MonoBehaviour
{
    private static bool hasHandled = false;

    void Start()
    {
        if (hasHandled) return;
        hasHandled = true;

        var notificationIntent = AndroidNotificationCenter.GetLastNotificationIntent();
        if (notificationIntent != null &&
            notificationIntent.Notification.IntentData == "reminder_triggered")
        {
            Debug.Log("App launched from reminder notification.");
            SceneManager.LoadScene("AR-1103-2 Meditation");
        }
    }
}

