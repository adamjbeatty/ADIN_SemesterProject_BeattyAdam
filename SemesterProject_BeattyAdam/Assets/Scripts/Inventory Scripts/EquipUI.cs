using System.Collections.Generic;
using UnityEngine;

public class EquipUI : MonoBehaviour
{
    public InventorySlot Armor;
    public InventorySlot LHand;
    public InventorySlot RHand;
    public InventorySlot Accessory1;
    public InventorySlot Accessory2;
    public InventorySlot Accessory3;

    public List<InventorySlot> slots = new List<InventorySlot>();
    public Unit selectedUnit;

    public CanvasScript canvas;
    public static EquipUI Instance { get; private set;}

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        
    }

    void Start()
    {
        canvas = FindAnyObjectByType<CanvasScript>();
        populateSlots();
        canvas.CloseEquipDisplay();
    }

    public void populateSlots()
    {
        Armor = null;
        LHand = null;
        RHand = null;
        Accessory1 = null;
        Accessory2 = null;
        Accessory3 = null;


        foreach(Transform child in canvas.EquipmentDisplay.transform.GetComponentsInChildren<RectTransform>())
        {
            if(child.CompareTag("InvSlot"))
            {
                InventorySlot script = child.GetComponent<InventorySlot>();
                switch (script.slot)
                {
                    case InventorySlot.Slot.Armor:
                        Armor = script;
                        break;
                    case InventorySlot.Slot.LHand:
                        LHand = script;
                        break;
                    case InventorySlot.Slot.RHand:
                        RHand = script;
                        break;
                    case InventorySlot.Slot.Accessory1:
                        Accessory1 = script;
                        break;
                    case InventorySlot.Slot.Accessory2:
                        Accessory2 = script;
                        break;
                    case InventorySlot.Slot.Accessory3:
                        Accessory3 = script;
                        break;
                    default:
                        slots.Add(script);
                        break;
                }
            }
        }
    }

    public void ClearUnitSlots()
    {
        Armor.ClearSlot();
        LHand.ClearSlot();
        RHand.ClearSlot();
        Accessory1.ClearSlot();
        Accessory2.ClearSlot();
        Accessory3.ClearSlot();
    }
    public void ShowUnitGear(Unit unit)
    {
        ClearUnitSlots();
        selectedUnit = unit;

        if(unit.Armor)
        {
            Armor.AddItem(unit.Armor);
        }
        if(unit.LHand)
        {
            LHand.AddItem(unit.LHand);
        }
        if(unit.RHand)
        {
            RHand.AddItem(unit.RHand);
        }
        if(unit.Accessory1)
        {
            Accessory1.AddItem(unit.Accessory1);
        }
        if(unit.Accessory2)
        {
            Accessory2.AddItem(unit.Accessory2);
        }
        if(unit.Accessory3)
        {
            Accessory3.AddItem(unit.Accessory3);
        }
    }
}
