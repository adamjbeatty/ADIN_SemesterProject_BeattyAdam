using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set;}


    public bool viewOnly;
    public Type currentType;
    public enum Type {unit, enemy, inventoryOnly, roster};

    private GlobalData globalData;
    private CanvasScript canvas;
    private List<InventorySlot> slots = new List<InventorySlot>();



    void Awake()
    {
        //Instance = this;
        //globalData = GlobalData.Instance;
    }
    void Start()
    {
        Instance = this;
        globalData = GlobalData.Instance;
        canvas = CanvasScript.Instance;

        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        print(globalData);
        PopulateInventory();
        print(slots.Count);

        canvas.CloseInventoryDisplay();
    }

    public void PopulateInventory()
    {
        ClearSlots();
        int i = 0;
        foreach(Equip item in GlobalData.Instance.Inventory)
        {
            slots[i].AddItem(item);
            i += 1;
        }
    }

    public void PopulateRoster()
    {
        
    }

    public InventorySlot FirstOpenSlot()
    {
        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            if(slot.item == null)
            {
                return slot;
            }
        }
        return null;
    }

    public void ClearSlots()
    {
        foreach(InventorySlot slot in slots)
        {
            slot.ClearSlot();
        }
    }
}
