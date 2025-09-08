using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MeditationManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject inputPanel;            
    public GameObject promptPanel;            

    public TMP_InputField minuteInput;        // Input/TimeInputRow/MinuteInput
    public TMP_InputField secondInput;        // Input/TimeInputRow/SecondInput

    public TMP_Text promptText;               // PromptPanel/Text (TMP)
    public Button startButton;                // Input/StartButton
    public Button finishButton;               // PromptPanel/FinishButton

    public TestAvatarLoaderMedtiation avatarLoader; 

    private string[] prompts = new string[]
    {
        "Close your eyes, imagine a sky filled with drifting clouds.",
        "Each cloud holds a worry, floating across your inner sky.",
        "With every breath, let the clouds grow lighter.",
        "Feel the sky within you becoming calm and clear."
    };

    void Start()
    {
        inputPanel.SetActive(true);
        promptPanel.SetActive(false);
        finishButton.gameObject.SetActive(false);

        //startButton.onClick.AddListener(OnStartMeditation);
        finishButton.onClick.AddListener(OnFinishClicked);
    }

    public void OnStartMeditation()
    {
        int minutes = int.TryParse(minuteInput.text, out var m) ? m : 0;
        int seconds = int.TryParse(secondInput.text, out var s) ? s : 0;
        float totalSeconds = minutes * 60 + seconds;

        if (totalSeconds <= 0)
        {
            promptPanel.SetActive(true);
            promptText.text = "Please enter a valid time.";
            return;
        }

        inputPanel.SetActive(false);
        promptPanel.SetActive(true);

        avatarLoader.SetMeditationDuration(totalSeconds);
        Debug.Log("total Seconds = " + totalSeconds);

        //StartCoroutine(DisplayPrompts(totalSeconds));
    }

    public void StartmeditationProcess(float totalSeconds)
    {
        StartCoroutine(DisplayPrompts(totalSeconds));
    }


    IEnumerator DisplayPrompts(float totalSeconds)
    {
        float interval = totalSeconds / prompts.Length;

        for (int i = 0; i < prompts.Length; i++)
        {
            promptText.text = prompts[i];
            yield return new WaitForSeconds(interval);
        }

        //finishButton.gameObject.SetActive(true);
        promptPanel.SetActive(false);
    }

    void OnFinishClicked()
    {
        // Reset Input
        promptPanel.SetActive(false);
        finishButton.gameObject.SetActive(false);
        inputPanel.SetActive(true);

        minuteInput.text = "";
        secondInput.text = "";
    }
}
