using UnityEngine;
using UnityEngine.UI;

public class DiaryPanelController : MonoBehaviour
{
    [Header("Main Diary Panel")]
    public GameObject diaryPanel; 

    [Header("Sub Panels")]
    public GameObject diaryPopupPanel;
    public GameObject diaryHistoryPanel;  

    [Header("Buttons")]
    public Button addDiaryButton;
    public Button viewDiaryButton;
    public Button closeButton;

    void Start()
    {
        // °´Å¥°ó¶¨
        addDiaryButton.onClick.AddListener(OpenAddDiary);
        viewDiaryButton.onClick.AddListener(OpenViewDiary);
        closeButton.onClick.AddListener(CloseDiaryPanel);

        diaryPanel.SetActive(false); 
    }

    public void OpenDiaryPanel()
    {
        diaryPanel.SetActive(true);
        addDiaryButton.gameObject.SetActive(true);
        viewDiaryButton.gameObject.SetActive(true);
        diaryHistoryPanel.SetActive(false);
        diaryPopupPanel.SetActive(false);

        closeButton.gameObject.SetActive(true);
    }

    void OpenAddDiary()
    {
        diaryPopupPanel.SetActive(true);
        diaryPanel.SetActive(true);
        diaryHistoryPanel.SetActive(false);
        addDiaryButton.gameObject.SetActive(false);
        viewDiaryButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(true);

    }

    void OpenViewDiary()
    {
        diaryHistoryPanel.SetActive(true);
        diaryPanel.SetActive(true);
        diaryPopupPanel.SetActive(false);
        addDiaryButton.gameObject.SetActive(false);
        viewDiaryButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(true);

    }

    public void CloseDiaryPanel()
    {
        diaryPanel.SetActive(false);
        
    }
}

