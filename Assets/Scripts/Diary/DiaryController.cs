using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class DiaryController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField diaryInputField;
    public TMP_Text diaryListText;
    public GameObject diaryPanel;

    [SerializeField] private ScrollRect scrollRect; 
    [SerializeField] private ContentSizeFitter fitter;

    private readonly string apiBaseUrl = "https://cf-tracker-api.sat-mobile-app.workers.dev";

    [System.Serializable]
    private struct DiaryPayload   // For uploading
    {
        public string content;
    }
    [System.Serializable]
    private class DiaryEntryDTO   // For parsing
    {
        public string date;
        public string content;
    }
    [System.Serializable]
    private class DiaryListDTO
    {
        public List<DiaryEntryDTO> results;
    }

    public void OnSaveDiaryClicked()
    {
        string content = diaryInputField.text.Trim();
        if (string.IsNullOrEmpty(content))
        {
            Debug.LogWarning("Diary is empty, nothing saved.");
            return;
        }

        StartCoroutine(SendDiary(content, success =>
        {
            if (success)
            {
                diaryInputField.text = string.Empty;
                StartCoroutine(FetchAllDiaries());
            }
        }));

        diaryPanel.SetActive(false);
    }
    public void OnViewDiaryClicked()
    {
        if (diaryPanel != null && !diaryPanel.activeSelf)
            diaryPanel.SetActive(true);      

        StartCoroutine(FetchAllDiaries());  
    }


    private IEnumerator SendDiary(string content, System.Action<bool> callback)
    {
        DiaryPayload payload = new DiaryPayload { content = content };
        string json = JsonUtility.ToJson(payload);

        UnityWebRequest req = new UnityWebRequest($"{apiBaseUrl}/diary/add", "POST")
        {
            uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json)),
            downloadHandler = new DownloadHandlerBuffer()
        };
        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("X-User-ID", UserIdManager.GetUserId());  // add userId

        yield return req.SendWebRequest();

        bool ok = req.result == UnityWebRequest.Result.Success;
        if (ok)
            Debug.Log("Diary uploaded to Cloudflare.");
        else
            Debug.LogError($"Upload failed ({req.responseCode}): {req.error}");

        callback?.Invoke(ok);
    }

    private IEnumerator FetchAllDiaries()
    {
        UnityWebRequest req = UnityWebRequest.Get($"{apiBaseUrl}/diary/all");
        req.SetRequestHeader("X-User-ID", UserIdManager.GetUserId());  // add userId

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Fetch diaries failed ({req.responseCode}): {req.error}");
            yield break;
        }

        string wrapped = $"{{\"results\":{req.downloadHandler.text}}}";
        DiaryListDTO dto = JsonUtility.FromJson<DiaryListDTO>(wrapped);

        string text = string.Empty;
        foreach (var e in dto.results)
        {
            text += $"<size=70%><color=#A0A0A0>{e.date}</color></size>\n{e.content}\n\n";
        }
        diaryListText.text = text;
    }
}

