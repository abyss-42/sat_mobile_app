using UnityEngine;
using System.Collections;

public class AvatarPopup : MonoBehaviour
{
    [Header("UI Controller")]
    public CanvasGroup popupGroup;       
    public float fadeDuration = 0.3f;       
    public float autoCloseDelay = 5f;        

    void Awake()
    {
        popupGroup.alpha = 0f;
        popupGroup.blocksRaycasts = false;
        popupGroup.interactable = false;
    }

    public void ShowPopup()
    {
        StartCoroutine(FadeIn());
        Invoke(nameof(HidePopup), autoCloseDelay);  
    }

    public void HidePopup()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        float t = 0f;
        popupGroup.blocksRaycasts = true;
        popupGroup.interactable = true;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            popupGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        popupGroup.alpha = 1f;
    }

    IEnumerator FadeOut()
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            popupGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }

        popupGroup.alpha = 0f;
        popupGroup.blocksRaycasts = false;
        popupGroup.interactable = false;
    }
}
