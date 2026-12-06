using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CanvasScript : MonoBehaviour
{
    public bool finalInventory = false;
    public string hubCamTarget;

    public Transform HubMainAnchor;
    public Transform HubShopAnchor;


    [SerializeField] Transform moveButton;
    [SerializeField] Transform meleeButton;
    [SerializeField] Transform shootButton;
    [SerializeField] Transform editUnitButton;
    [SerializeField] Transform turnButton;
    public GameObject combatButton;

    [SerializeField] Transform turnText;
    [SerializeField] Transform directionText;
    [SerializeField] Transform endText;

    public GameObject EquipmentDisplay;
    [SerializeField] GameObject InventoryDisplay;
    [SerializeField] GameObject StatDisplay;
    [SerializeField] GameObject RetreivalDisplay;
    [SerializeField] GameObject ShopDisplay; 
    [SerializeField] GameObject SelectionBar;
    [SerializeField] StatsUI statsUI;
    [SerializeField] GameObject PopupMenu;
    [SerializeField] GameObject CurrencyDisplay;
    [SerializeField] GameObject PauseMenu;
    [SerializeField] GameObject PMMain;
    [SerializeField] GameObject PMSettings;

    [SerializeField] List<GameObject> loadoutSelectors;

    [SerializeField] GameObject saveButton;
    [SerializeField] GameObject loadButton;


    public GameObject ShopButton;
    public GameObject LeaveShopButton;

    [SerializeField] GameObject ActionPanal;

    [SerializeField] Transform Initiative;

    [SerializeField] GameObject DebugPanel;
    [SerializeField] Transform DebugTextParent;
    [SerializeField] GameObject TextBlock;
    [SerializeField] List<Equip> testLoot;

    public GameObject EquipDisplayButton;


    public Unit displayedUnit;
    private float pausedTimeScale;


    public static CanvasScript Instance { get; private set;}

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        //CloseAllDisplays(false);
        HideSelectionBar();
        //CloseShopDisplay();
        LeaveShopButton.SetActive(false);
        CloseCurrencyDisplay();
        hubCamTarget = "Main";
        //HubSetup();
    }

    void Update()
    {
        if(UnityEngine.InputSystem.Keyboard.current.f3Key.wasPressedThisFrame)
        {
            if(DebugPanel.activeSelf)
            {
                DebugPanel.SetActive(false);
            }
            else
            {
                DebugPanel.SetActive(true);
            }
        }

        CurrencyDisplay.GetComponentInChildren<TextMeshProUGUI>().text = $"{GlobalData.Instance.currency:N0}";
    }

    public void CombatSetup()
    {
        Initiative.gameObject.SetActive(true);
        ClearInitiative();

        ActionPanal.SetActive(true);
        combatButton.SetActive(false);
        ShopButton.SetActive(false);
        LeaveShopButton.SetActive(false);
        BlockAllButtons();
        BlockTurnButton();
        CloseEquipDisplay();
        CloseInventoryDisplay();
        HideSelectionBar();
        CloseCurrencyDisplay();
        LeaveShopButton.SetActive(false);
        ShopButton.SetActive(false);

        hubCamTarget = "N/A";

        EquipDisplayButton.GetComponent<Button>().interactable = true;
    }
    public void HubSetup()
    {
        BlockAllButtons();
        CloseEquipDisplay();
        CloseInventoryDisplay();
        CloseRetrievalDisplay();
        CloseShopDisplay();
        ShopButton.SetActive(true);
        Initiative.gameObject.SetActive(false);
        ActionPanal.SetActive(false);
        combatButton.SetActive(true);
        LeaveShopButton.SetActive(false);
        ShopButton.SetActive(true);

        hubCamTarget = "Main";

        EquipDisplayButton.GetComponent<Button>().interactable = true;
        ShopUI.Instance.PopulateSlots(GlobalData.Instance.ShopPool(10));
    }


    public void ClearInitiative()
    {
        foreach(Transform child in Initiative.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void ConnectButtons(UnitController controllerScript, TurnManager turnScript)
    {
        moveButton.GetComponent<Button>().onClick.AddListener(controllerScript.Move_Pressed);
        meleeButton.GetComponent<Button>().onClick.AddListener(controllerScript.melee_Pressed);
        shootButton.GetComponent<Button>().onClick.AddListener(controllerScript.Shoot_Pressed);
        turnButton.GetComponent<Button>().onClick.AddListener(controllerScript.Turn_Pressed);
        editUnitButton.GetComponent<Button>().onClick.AddListener(controllerScript.EditUnitPressed);
    }



    public void BlockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = false;
        meleeButton.GetComponent<Button>().interactable = false;
        shootButton.GetComponent<Button>().interactable = false;
        turnButton.GetComponent<Button>().interactable = false;
        editUnitButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMoveButton()
    {
        moveButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMeleeButton()
    {
        meleeButton.GetComponent<Button>().interactable = false;
    }
    public void BlockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockEditButton()
    {
        editUnitButton.GetComponent<Button>().interactable = false;
    }
    public void BlockTurnButton()
    {
        turnButton.GetComponent<Button>().interactable = false;
        //turnButton.gameObject.SetActive(false);
    }





    public void UnblockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = true;
        meleeButton.GetComponent<Button>().interactable = true;
        shootButton.GetComponent<Button>().interactable = true;
        turnButton.GetComponent<Button>().interactable = true;
        editUnitButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMoveButton()
    {
        moveButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMeleeButton()
    {
        meleeButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockEditButton()
    {
        editUnitButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockTurnButton()
    {
        turnButton.GetComponent<Button>().interactable = true;
        //turnButton.gameObject.SetActive(true);
    }




    public void ShowEndText()
    {
        endText.GetComponent<TextMeshProUGUI>().enabled = true;
    }
    public void HideEndText()
    {
        endText.GetComponent<TextMeshProUGUI>().enabled = false;
    }




    public void SetTurnText(string newText)
    {
        turnText.GetComponent<TextMeshProUGUI>().text = newText;
    }
    public void SetDirectionText(string newText)
    {
        directionText.GetComponent<TextMeshProUGUI>().text = newText;
    }



    public void AddInitiativeBlock(Transform block)
    {
        block.SetParent(Initiative, false);
    }

    public void ShowSelectionBar()
    {
        SelectionBar.SetActive(true);
    }
    public void HideSelectionBar()
    {
        SelectionBar.SetActive(false);
    }


    public void OpenInventoryDisplay()
    {
        InventoryDisplay.SetActive(true);
        ShowSelectionBar();
    }
    public void CloseInventoryDisplay()
    {
        InventoryDisplay.SetActive(false);
    }

    public void OpenStatsDisplay()
    {
        StatDisplay.SetActive(true);
        statsUI.HideData();
    }
    public void CloseStatsDisplay()
    {
        StatDisplay.SetActive(false);
    }


    public void OpenRetrievalDisplay()
    {
        CloseEquipDisplay();
        CloseShopDisplay();
        if(RetreivalDisplay != null)
        {
            RetreivalDisplay.SetActive(true);
            PopupMenu.SetActive(false);
        }
    }
    public void CloseRetrievalDisplay()
    {
        if(RetreivalDisplay != null)
        {
            RetreivalDisplay.SetActive(false);
            PopupMenu.SetActive(false);
        }
    }

    public void OpenCurrencyDisplay()
    {
        CurrencyDisplay.SetActive(true);
    }
    public void CloseCurrencyDisplay()
    {
        CurrencyDisplay.SetActive(false);
    }

    public void OpenEquipDisplay()
    {
        OpenEquipDisplay(null);
    }
    public void OpenEquipDisplay(Unit unit)
    {
        CloseRetrievalDisplay();
        CloseShopDisplay();
        if(EquipmentDisplay != null)
        {
            EquipmentDisplay.SetActive(true);
            PopupMenu.SetActive(false);

            if(unit != null)
            {
                displayedUnit = unit;
            }
            if(displayedUnit != null)
            {
                EquipmentDisplay.GetComponent<EquipUI>().ShowUnitGear(displayedUnit);
            }
        }
    }
    public void CloseEquipDisplay()
    {
        if(EquipmentDisplay != null)
        {
            EquipmentDisplay.SetActive(false);
            PopupMenu.SetActive(false);
            EquipmentDisplay.GetComponent<EquipUI>().ClearUnitSlots();
        }
    }

    public void OpenShopDisplay()
    {
        CloseRetrievalDisplay();
        CloseEquipDisplay();

        ShopDisplay.SetActive(true);

        List<InventorySlot> shopSlots = new List<InventorySlot>(ShopDisplay.GetComponentsInChildren<InventorySlot>());

        //foreach(InventorySlot slot in shopSlots)
        //{
        //    slot.ClearSlot();
        //}

        //int i = 0;
        //foreach(Equip item in GlobalData.Instance.shop)
        //{
        //    shopSlots[i].AddItem(item);
        //}
    }

    public void CloseShopDisplay()
    {
        ShopDisplay.SetActive(false);
        PopupMenu.SetActive(false);

    }


    public void CloseAllDisplays(bool reset)
    {
        CloseCurrencyDisplay();
        CloseInventoryDisplay();
        CloseStatsDisplay();
        CloseEquipDisplay();
        CloseRetrievalDisplay();
        CloseShopDisplay();
        HideSelectionBar();

        foreach(GameObject obj in loadoutSelectors)
        {
            obj.SetActive(false);
        }

        if(reset)
        {
            Camera.main.GetComponent<CameraControl>().Reset();
        }

        if(finalInventory)
        {
            finalInventory = false;
            RetrievalUI.Instance.items = new List<Equip>();
            RetrievalUI.Instance.ClearSlots();
            GlobalData.Instance.HubSetup();
        }
    }

    public void StartLoadoutSelection()
    {
        //CloseAllDisplays(false);
        OpenStatsDisplay();
        FindAnyObjectByType<CameraControl>().controlLock = true;
        combatButton.GetComponent<Button>().interactable = false;

        foreach(GameObject container in loadoutSelectors)
        {
            container.SetActive(true);
            container.GetComponent<LoadoutSelector>().SetLoadout();
        }
    }

    public void EndLoadoatSelection()
    {
        CloseAllDisplays(false);
        combatButton.GetComponent<Button>().interactable = true;
        FindAnyObjectByType<CameraControl>().controlLock = false;
    }


    public void ClickShopButton()
    {
        CloseAllDisplays(false);
        combatButton.SetActive(false);
        ShopButton.SetActive(false);
        hubCamTarget = "Shop";

        Camera.main.GetComponent<CameraControl>().FlyTo(HubShopAnchor);
    }

    public void ClickLeaveShopButton()
    {
        CloseAllDisplays(false);
        combatButton.SetActive(false);
        LeaveShopButton.SetActive(false);
        hubCamTarget = "Main";
        HideAllValues(InventoryDisplay);

        Camera.main.GetComponent<CameraControl>().FlyTo(HubMainAnchor);
    }

    public void ShowSellValues()
    {
        foreach(InventorySlot iSlot in InventoryDisplay.GetComponentsInChildren<InventorySlot>())
        {
            if(iSlot.item != null)
            {
                iSlot.DisplayValue();
            }
        }
    }
    public void HideAllValues(GameObject parent)
    {
        foreach(InventorySlot iSlot in parent.GetComponentsInChildren<InventorySlot>())
        {
            iSlot.DisplayValue();
        }
    }

    public void EnableLoad()
    {
        loadButton.GetComponent<Button>().interactable = true;
    }

    public void OpenPauseMenu()
    {
        pausedTimeScale = Time.timeScale;
        Time.timeScale = 0;

        PauseMenu.SetActive(true);
        SwapPMMain();

        if(SceneManager.GetActiveScene().name == "Hub")
        {
            saveButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            saveButton.GetComponent<Button>().interactable = false;       
        }

        if(PlayerPrefs.HasKey("saveData"))
        {
            loadButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            loadButton.GetComponent<Button>().interactable = false;       
        }
    }

    public void ClosePauseMenu()
    {
        Time.timeScale = pausedTimeScale;

        PauseMenu.SetActive(false);
    }

    public void SwitchMenu(GameObject menu)
    {
        PMMain.SetActive(false);
        PMSettings.SetActive(false);

        menu.SetActive(true);
    }

    public void SwapPMMain()
    {
        SwitchMenu(PMMain);
    }
    public void SwapPMSettings()
    {
        SwitchMenu(PMSettings);
    }



    public void Print(string source, string text)
    {
        GameObject newText = Instantiate(TextBlock, new Vector3(0,0,0), Quaternion.identity);
        newText.transform.SetParent(DebugTextParent);
        newText.GetComponent<Text>().text = $"{source}|| {text}";

        LayoutRebuilder.ForceRebuildLayoutImmediate(DebugPanel.GetComponent<RectTransform>());
    }
}
