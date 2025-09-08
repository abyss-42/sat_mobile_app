using TMPro;
using UnityEngine;

public class ExpressionController : MonoBehaviour
{
    [Header("UI Dropdown")]
    public TMP_Dropdown expressionDropdown;

    [Header("Facial Expression Control")]
    public FacialSwitcher facialSwitcher;

    void Start()
    {
        if (expressionDropdown != null)
            expressionDropdown.onValueChanged.AddListener(OnExpressionSelected);
    }

    void OnExpressionSelected(int index)
    {
        string selectedExpression = expressionDropdown.options[index].text;

        switch (selectedExpression)
        {
            case "Idle":
                facialSwitcher.SetIdle();
                break;
            case "Happy":
                facialSwitcher.SetHappy();
                break;
            case "Sad":
                facialSwitcher.SetSad();
                break;
            default:
                Debug.LogWarning("Unknown expression: " + selectedExpression);
                break;
        }
    }
}
