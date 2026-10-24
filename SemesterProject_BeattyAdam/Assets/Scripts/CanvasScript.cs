using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class CanvasScript : MonoBehaviour
{
    [SerializeField] Transform moveButton;
    [SerializeField] Transform meleeButton;
    [SerializeField] Transform shootButton;
    [SerializeField] Transform turnButton;
    [SerializeField] GameObject combatButton;

    [SerializeField] Transform turnText;
    [SerializeField] Transform directionText;
    [SerializeField] Transform endText;

    public GameObject EquipmentDisplay;
    [SerializeField] GameObject InventoryDisplay;
    [SerializeField] GameObject PopupMenu;

    [SerializeField] GameObject ActionPanal;

    [SerializeField] Transform Initiative;

    [SerializeField] GameObject DebugPanel;
    [SerializeField] Transform DebugTextParent;
    [SerializeField] GameObject TextBlock;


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
        //InventoryDisplay.SetActive(false);
    }

    void Update()
    {
        if(UnityEngine.InputSystem.Keyboard.current.f1Key.wasPressedThisFrame)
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
    }

    public void CombatSetup()
    {
        Initiative.gameObject.SetActive(true);
        foreach(Transform child in Initiative.transform)
        {
            Destroy(child.gameObject);
        }
        ActionPanal.SetActive(true);
        combatButton.SetActive(false);
        BlockAllButtons();
        CloseEquipDisplay();
        CloseInventoryDisplay();
    }
    public void HubSetup()
    {
        BlockAllButtons();
        CloseEquipDisplay();
        CloseInventoryDisplay();
        Initiative.gameObject.SetActive(false);
        ActionPanal.SetActive(false);
        combatButton.SetActive(true);
    }

    public void ConnectButtons(UnitController controllerScript, TurnManager turnScript)
    {
        moveButton.GetComponent<Button>().onClick.AddListener(controllerScript.Move_Pressed);
        meleeButton.GetComponent<Button>().onClick.AddListener(controllerScript.melee_Pressed);
        shootButton.GetComponent<Button>().onClick.AddListener(controllerScript.Shoot_Pressed);
        turnButton.GetComponent<Button>().onClick.AddListener(turnScript.endTurn);
    }



    public void BlockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = false;
        meleeButton.GetComponent<Button>().interactable = false;
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMoveButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockMeleeButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
    }
    public void BlockTurnButton()
    {
        shootButton.GetComponent<Button>().interactable = false;
        turnButton.gameObject.SetActive(false);
    }





    public void UnblockAllButtons()
    {
        moveButton.GetComponent<Button>().interactable = true;
        meleeButton.GetComponent<Button>().interactable = true;
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMoveButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockMeleeButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockShootButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
    }
    public void UnblockTurnButton()
    {
        shootButton.GetComponent<Button>().interactable = true;
        turnButton.gameObject.SetActive(true);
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


    public void OpenInventoryDisplay()
    {
        InventoryDisplay.SetActive(true);
        //InventoryDisplay.GetComponentInChildren<InventoryUI>().PopulateInventory();
    }
    public void CloseInventoryDisplay()
    {
        InventoryDisplay.SetActive(false);
    }

    public void OpenEquipDisplay(Unit unit)
    {
        EquipmentDisplay.SetActive(true);
        PopupMenu.SetActive(false);
        EquipmentDisplay.GetComponent<EquipUI>().ShowUnitGear(unit);
    }
    public void CloseEquipDisplay()
    {
        EquipmentDisplay.SetActive(false);
        PopupMenu.SetActive(false);
        EquipmentDisplay.GetComponent<EquipUI>().ClearUnitSlots();
    }



    public void Print(string source, string text)
    {
        GameObject newText = Instantiate(TextBlock, new Vector3(0,0,0), Quaternion.identity);
        newText.transform.SetParent(DebugTextParent);
        newText.GetComponent<Text>().text = $"{source}|| {text}";

        LayoutRebuilder.ForceRebuildLayoutImmediate(DebugPanel.GetComponent<RectTransform>());
    }
}
