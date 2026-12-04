using System.Collections.Generic;
using UnityEngine;

public class RetrievalUI : MonoBehaviour
{

    public static RetrievalUI Instance;

    private GlobalData globalData;
    private CanvasScript canvas;
    private List<InventorySlot> slots = new List<InventorySlot>();
    public List<Equip> items = new List<Equip>();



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
        globalData = GlobalData.Instance;
        canvas = CanvasScript.Instance;

        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        canvas.CloseRetrievalDisplay();
        
    }

    public void PopulateSlots(List<Equip> retrievalList)
    {
        items = retrievalList;
        ClearSlots();
        PopulateSlots();
    }

    public void PopulateSlots()
    {
        ClearSlots();
        if(items != null && items.Count != 0)
        {
            int i = 0;
            foreach(Equip item in items)
            {
                if(slots.Count > i)
                {
                    slots[i].AddItem(item);
                }
                i += 1;
            }
        }
    }

    public void ClearSlots()
    {
        foreach(InventorySlot slot in slots)
        {
            slot.ClearSlot();
        }
    }
}
