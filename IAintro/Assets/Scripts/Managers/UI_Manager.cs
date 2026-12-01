using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    #region SINGLETON
    static UI_Manager uiManager;
    public static UI_Manager instance
    {
        get
        {
            return RequestUIManager();
        }
    }

    private static UI_Manager RequestUIManager()
    {
        if (!uiManager)
        {
            GameObject steeringObstacleManagerObj = new GameObject("UI_manager");
            uiManager = steeringObstacleManagerObj.AddComponent<UI_Manager>();
        }
        return uiManager;
    }

    private void Awake()
    {
        if (uiManager == null)
        {
            uiManager = this;

        }
        else if (uiManager != this)
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region VARS
    [SerializeField] Slider fishAmountSlider;
    [SerializeField] TextMeshProUGUI fishAmountTypeText;
    #endregion

    public void UpdateFishAmountUI(List<int> fishAmount)
    {
        string info = "";
        FishPrefabs fish_db = FishManager.instance.fishDatabase;

        for (int currentFish = 0; currentFish < fish_db.arrayPrefabs2D.Length; currentFish++)
        {
            string label = fish_db.arrayPrefabs2D[currentFish].label.ToString();
            if(label.Contains("2D"))
                info += $"<voffset=10><sprite name=\"{label}\"></voffset> {fishAmount[currentFish]}";
            if (currentFish < fishAmount.Count - 1) info += ",    ";
        }

        fishAmountTypeText.text = info;
    }
}
