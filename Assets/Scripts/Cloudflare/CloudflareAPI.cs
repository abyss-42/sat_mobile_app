using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class CloudflareAPI : MonoBehaviour
{
    private string baseUrl = "https://cf-tracker-api.sat-mobile-app.workers.dev";

    [System.Serializable]
    public class DiaryEntry
    {
        public string content;
    }

    [System.Serializable]
    public class Diary
    {
        public int id;
        public string date;
        public string content;
    }

    [System.Serializable]
    public class DiaryList
    {
        public List<Diary> results;
    }

    [System.Serializable]
    public class MeditationWeekResult
    {
        public int count;
    }

    public IEnumerator AddMeditationLog()
    {
        UnityWebRequest request = UnityWebRequest.PostWwwForm($"{baseUrl}/meditation/add", "");
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            Debug.Log("? ڤ���¼������");
        else
            Debug.LogError("? ����ʧ��: " + request.error);
    }

    public IEnumerator GetMeditationDaysThisWeek()
    {
        UnityWebRequest request = UnityWebRequest.Get($"{baseUrl}/meditation/week");
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            MeditationWeekResult result = JsonUtility.FromJson<MeditationWeekResult>(request.downloadHandler.text);
            Debug.Log($"?? ����ڤ������: {result.count}");
        }
        else
            Debug.LogError("? ��ȡʧ��: " + request.error);
    }

    public IEnumerator AddDiary(string content)
    {
        DiaryEntry entry = new DiaryEntry { content = content };
        string json = JsonUtility.ToJson(entry);

        UnityWebRequest request = new UnityWebRequest($"{baseUrl}/diary/add", "POST");
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            Debug.Log("? �ռ����ϴ�");
        else
            Debug.LogError("? �ϴ�ʧ��: " + request.error);
    }

    public IEnumerator GetAllDiaries()
    {
        UnityWebRequest request = UnityWebRequest.Get($"{baseUrl}/diary/all");
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string wrapped = "{\"results\":" + request.downloadHandler.text + "}";
            DiaryList diaryList = JsonUtility.FromJson<DiaryList>(wrapped);
            foreach (var d in diaryList.results)
            {
                Debug.Log($"?? {d.date}: {d.content}");
            }
        }
        else
            Debug.LogError("? ��ȡ�ռ�ʧ��: " + request.error);
    }
}

