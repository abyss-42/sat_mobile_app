using UnityEngine;
using UnityEngine.UI;

public class InfoPanelController : MonoBehaviour
{
    public GameObject infoPanel;     
    public Button toggleButton;     
    public Button closeButton;       

    void Start()
    {
        infoPanel.SetActive(false);  

        toggleButton.onClick.AddListener(OpenPanel);
        closeButton.onClick.AddListener(ClosePanel);
    }

    void OpenPanel()
    {
        infoPanel.SetActive(true);
    }

    void ClosePanel()
    {
        infoPanel.SetActive(false);
    }
}
