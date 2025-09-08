using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BlackOverlayFade : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.2f;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    public void StartFadeAndLoad(string nextScene)
    {
        StartCoroutine(FadeAndLoad(nextScene));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        canvasGroup.blocksRaycasts = true;

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
 
        SceneManager.LoadScene(sceneName);
    }
}
