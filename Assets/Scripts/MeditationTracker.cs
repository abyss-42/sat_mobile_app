using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;

public class MeditationTracker : MonoBehaviour
{
    public string apiBaseUrl = "https://cf-tracker-api.sat-mobile-app.workers.dev";

    [Header("Cached meditation count (this week)")]
    public int meditationCount = -1;

    [System.Serializable]
    public class MeditationWeekResult
    {
        public int count;
    }

    public void AddLog()
    {
        StartCoroutine(SendMeditationLog());
    }

    public void FetchMeditationDataWithCallback(Action<int> onResult)
    {
        StartCoroutine(FetchMeditationWeekCount((count) =>
        {
            meditationCount = count;
            onResult?.Invoke(count);
        }));
    }

    // send POST /meditation/add
    private IEnumerator SendMeditationLog()
    {
        string userId = UserIdManager.GetUserId();
        UnityWebRequest request = UnityWebRequest.PostWwwForm($"{apiBaseUrl}/meditation/add", "");
        request.SetRequestHeader("X-User-ID", userId);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            Debug.Log("Meditation log added to Cloudflare");
        else
            Debug.LogError("Failed to add meditation log: " + request.error);
    }

    // send GET /meditation/week
    private IEnumerator FetchMeditationWeekCount(Action<int> onResult)
    {
        string userId = UserIdManager.GetUserId();
        UnityWebRequest request = UnityWebRequest.Get($"{apiBaseUrl}/meditation/week");
        request.SetRequestHeader("X-User-ID", userId);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            MeditationWeekResult result = JsonUtility.FromJson<MeditationWeekResult>(request.downloadHandler.text);
            Debug.Log("This week's meditation count: " + result.count);
            onResult?.Invoke(result.count);
        }
        else
        {
            Debug.LogError("Failed to fetch meditation count: " + request.error);
            onResult?.Invoke(0);
        }
    }
}
