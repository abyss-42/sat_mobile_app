using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GrowthPageUI : MonoBehaviour
{
    public MeditationTracker tracker;   
    public TextMeshProUGUI dayCountText;
    public TextMeshProUGUI d; 

    public Image treeImage;
    public Sprite[] treeStages;



    void Start()
    {
        tracker.FetchMeditationDataWithCallback(UpdateGrowthUI);
    }

    void UpdateGrowthUI(int count)
    {
        dayCountText.text = count.ToString();
        d.text = (count == 1) ? "day" : "days";

        int stage = 0;
        if (count >= 2 && count <= 3) stage = 1;
        else if (count >= 4 && count <= 5) stage = 2;
        else if (count >= 6) stage = 3;

        treeImage.sprite = treeStages[stage];
    }

}

