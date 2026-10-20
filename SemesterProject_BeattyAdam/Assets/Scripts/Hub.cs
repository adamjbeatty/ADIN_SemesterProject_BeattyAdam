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
        
    }

    private void OnEnable()
    {
        CameraControl.OnClick += Click;
        CameraControl.OnRClick += RClick;
    }
    private void OnDisable()
    {
        CameraControl.OnClick -= Click;
        CameraControl.OnRClick -= RClick;
    }


    private void Click()
    {
        if(camera.target != null)
        {
            if(camera.target.CompareTag("Unit"))
            {
                OpenEquipOnUnit(camera.target.GetComponentInParent<Unit>());
            }
        }
    }

    private void RClick()
    {
        CloseEquip();
    }


    private void OpenEquipOnUnit(Unit unit)
    {
        canvas.OpenEquipDisplay(unit);
        canvas.OpenInventoryDisplay();
    }
    private void CloseEquip()
    {
        canvas.CloseEquipDisplay();
        canvas.CloseInventoryDisplay();
    }
}
