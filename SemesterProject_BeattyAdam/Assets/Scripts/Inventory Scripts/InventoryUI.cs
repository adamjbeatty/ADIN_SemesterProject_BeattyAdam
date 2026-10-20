using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set;}


    private GlobalData globalData;
    private List<InventorySlot> slots = new List<InventorySlot>();



    void Awake()
    {
    }
    void Start()
    {
        Instance = this;
        globalData = GlobalData.Instance;

        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        print(globalData);
        PopulateInventory();
        print(slots.Count);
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
