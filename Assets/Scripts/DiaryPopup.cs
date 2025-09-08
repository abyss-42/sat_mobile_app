using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DiaryPopup : MonoBehaviour
{
    public GameObject popupPanel; 
    public TMP_InputField diaryInput;    
    public Button saveButton;
    public Button closeButton;

    private DiaryDatabase diaryDb;

    void Start()
    {
        diaryDb = new DiaryDatabase();

        saveButton.onClick.AddListener(SaveDiary);
        closeButton.onClick.AddListener(ClosePopup);

        popupPanel.SetActive(false); 
    }

    public void OpenPopup()
    {
        diaryInput.text = "";
        popupPanel.SetActive(true);
    }

    public void ClosePopup()
    {
        popupPanel.SetActive(false);
    }

    void SaveDiary()
    {
        string content = diaryInput.text.Trim();
        if (string.IsNullOrEmpty(content))
        {
            Debug.LogWarning("The diary entry is empty and has not been saved.");
            return;
        }

        diaryDb.AddDiary(content);
        ClosePopup();
    }

    void OnDestroy()
    {
        diaryDb?.Close();
    }
}


