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
                ActivateFishTank();
                FishManager.instance.currentFishDimension = FishManager.FISH_DIMENSION._2D;
            });
                
            threeD_Button.onClick.AddListener(() => {
                ActivateFishTank();
                FishManager.instance.currentFishDimension = FishManager.FISH_DIMENSION._3D;
            });
        }
                
    }


    private void ActivateFishTank()
    {
        menuScene_go.SetActive(false);
        peceraScene_go.SetActive(true);
    }

    private void ActivateMenu()
    {
        menuScene_go.SetActive(true);
        peceraScene_go.SetActive(false);
 
    }
}
