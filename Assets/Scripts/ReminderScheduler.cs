using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Notifications.Android;

using System.Collections;
using static UnityEngine.Rendering.DebugUI.Table;

public class ReminderScheduler : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField hourInput;
    public TMP_InputField minuteInput;
    public TMP_InputField reminderTextInput;
    public Button setReminderButton;

    public GameObject successPopupPanel;

    private void Start()
    {
        setReminderButton.onClick.AddListener(OnSetReminder);

        // Register for the Android Channel
        var channel = new AndroidNotificationChannel()
        {
            Id = "reminder_channel",
            Name = "Reminders",
            Importance = Importance.Default,
            Description = "Wellness reminders",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    public void OnSetReminder()
    {
        // Read user input
        int hour = int.TryParse(hourInput.text, out var h) ? h : 0;
        int minute = int.TryParse(minuteInput.text, out var m) ? m : 0;
        string reminderText = reminderTextInput.text;
        if (string.IsNullOrWhiteSpace(reminderText))
        {
            reminderText = "Pause and Breathe";
        }

        PlayerPrefs.SetString("ReminderText", reminderText);
        PlayerPrefs.SetInt("FromReminder", 1); 
        PlayerPrefs.Save();

        DateTime now = DateTime.Now;
        DateTime fireTime;
        if (hour == 0 && minute == 0)
        {
            fireTime = DateTime.Now.AddSeconds(10);
            Debug.Log("If the user does not enter a time, the default setting is a reminder after 10 seconds.");
        }
        else
        {
            fireTime = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);
            if (fireTime <= now)
            {
                fireTime = fireTime.AddDays(1);
            }
        }

        //DateTime fireTime = DateTime.Now.AddSeconds(10);

        Debug.Log($"Daily reminder scheduled at: {fireTime}, Message: {reminderText}");

        var notification = new AndroidNotification
        {
            Title = "Time to Reflect",
            Text = reminderText,
            FireTime = fireTime,
            //RepeatInterval = TimeSpan.FromDays(1),
            IntentData = "reminder_triggered"
        };

        AndroidNotificationCenter.CancelAllDisplayedNotifications();
        AndroidNotificationCenter.SendNotification(notification, "reminder_channel");

        StartCoroutine(ShowSuccessPopup());
    }

    private IEnumerator ShowSuccessPopup()
    {
        successPopupPanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        successPopupPanel.SetActive(false);
    }

}
