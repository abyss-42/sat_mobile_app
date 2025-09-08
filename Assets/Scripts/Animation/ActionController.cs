using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionController : MonoBehaviour
{
    [Header("UI Dropdown")]
    public TMP_Dropdown actionDropdown;

    [Header("Animation Control")]
    public AnimationManager animationManager;

    void Start()
    {
        if (actionDropdown != null)
            actionDropdown.onValueChanged.AddListener(OnActionSelected);
    }

    void OnActionSelected(int index)
    {
        string selectedAction = actionDropdown.options[index].text;

        switch (selectedAction)
        {
            case "Idle":
                animationManager.SetIdle();
                break;
            case "Dance":
                animationManager.Dance();
                break;
            case "Angry":
                animationManager.Angry();
                break;
            default:
                Debug.LogWarning("Unknown action: " + selectedAction);
                break;
        }
    }
}


