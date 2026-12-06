using UnityEngine;

public class Hub : MonoBehaviour
{

    CameraControl camera;
    CanvasScript canvas;


    void Awake()
    {
        camera = FindAnyObjectByType<CameraControl>();
        canvas = FindAnyObjectByType<CanvasScript>();
    }
    void Start()
    {
        //GlobalData.Instance.HubSetup();
    }

    private void OnEnable()
    {
        CameraControl.OnClick += Click;
        CameraControl.OnRClick += RClick;
        CameraControl.OnFlyToEnd += CamMoveEnded;
    }
    private void OnDisable()
    {
        CameraControl.OnClick -= Click;
        CameraControl.OnRClick -= RClick;
        CameraControl.OnFlyToEnd -= CamMoveEnded;
    }


    private void Click()
    {
        if(camera.target != null)
        {
            if(camera.target.CompareTag("Unit"))
            {
                camera.DisplayUnit(camera.target.GetComponentInParent<Unit>());
                //OpenEquipOnUnit(camera.target.GetComponentInParent<Unit>());
            }
        }
    }

    private void RClick()
    {
        if(camera.inspectedUnit != null)
        {
            camera.Reset();
        }
    }

    private void CamMoveEnded()
    {
        if(CanvasScript.Instance.hubCamTarget == "Main")
        {
            CanvasScript.Instance.ShopButton.SetActive(true);
            CanvasScript.Instance.combatButton.SetActive(true);
        }
        else if(CanvasScript.Instance.hubCamTarget == "Shop")
        {
            CanvasScript.Instance.LeaveShopButton.SetActive(true);
            CanvasScript.Instance.OpenCurrencyDisplay();

            CanvasScript.Instance.OpenInventoryDisplay();
            CanvasScript.Instance.OpenStatsDisplay();
            CanvasScript.Instance.OpenShopDisplay();
            //ShopUI.Instance.PopulateSlots();
            CanvasScript.Instance.ShowSellValues();

            CanvasScript.Instance.HideSelectionBar();
        }
        else
        {
            
        }
    }


    private void OpenEquipOnUnit(Unit unit)
    {
        canvas.OpenEquipDisplay(unit);
        canvas.OpenInventoryDisplay();
        canvas.OpenStatsDisplay();
    }
    private void CloseEquip()
    {
        canvas.CloseEquipDisplay();
        canvas.CloseInventoryDisplay();
        canvas.CloseStatsDisplay();
    }
}
