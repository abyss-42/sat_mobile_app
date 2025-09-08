using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneLoader : MonoBehaviour
{
       public BlackOverlayFade blackOverlayFade;
    public void LoadHome()
    {
        SceneManager.LoadScene(SceneNames.Home);

    }

    public void LoadReminderPage()
    {
        SceneManager.LoadScene(SceneNames.ReminderPage);
    }

    public void LoadArReminder()
    {
        SceneManager.LoadScene(SceneNames.ArReminder);
    }

    public void LoadMeditation()
    {
        SceneManager.LoadScene(SceneNames.Meditation);
    }

    public void LoadTracker()
    {
        SceneManager.LoadScene(SceneNames.Tracker);
    }

    public void LoadAvatar()
    {
        SceneManager.LoadScene(SceneNames.Avatar);
    }

    public void LoadArAvatar()
    {
        SceneManager.LoadScene(SceneNames.ArAvatar);
    }

    public void LoadAr11032()
    {
        SceneManager.LoadScene(SceneNames.Ar11032);
    }

    public void LoadAr11032Meditation()
    {
        SceneManager.LoadScene(SceneNames.Ar11032Meditation);
    }

    public void LoadAr11032Meditationcloud()
    {
        SceneManager.LoadScene("AR-1103-2 Meditation cloud");
    }

    public void LoadMeditationSetup()
    {
        SceneManager.LoadScene("MeditationSetup");
    }


}
