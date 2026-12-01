using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ScenesManager : MonoBehaviour
{
    [Header("UI Scenes Management")]
    [SerializeField] Button twoD_Button;
    [SerializeField] Button threeD_Button;

    [Header("Scenes Objects")]
    [SerializeField] GameObject peceraScene_go;
    [SerializeField] GameObject menuScene_go;

    private void Awake()
    {
        if (twoD_Button != null && peceraScene_go != null && threeD_Button != null)
        {
            twoD_Button.onClick.AddListener(() => {
                FishManager.instance.currentFishDimension = FISH_DIMENSION._2D;
                ActivateFishTank();
            });
                
            threeD_Button.onClick.AddListener(() => {
                FishManager.instance.currentFishDimension = FISH_DIMENSION._3D;
                ActivateFishTank();
            });
        }
                
    }


    private void ActivateFishTank()
    {
        menuScene_go.SetActive(false);
        peceraScene_go.SetActive(true);
        FishManager.instance.StartingFish();
    }

    private void ActivateMenu()
    {
        menuScene_go.SetActive(true);
        peceraScene_go.SetActive(false);
 
    }
}
