using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set;}


    public bool viewOnly;
    public Type currentType;
    public enum Type {unit, enemy, inventoryOnly, roster};

    private GlobalData globalData;
    private CanvasScript canvas;
    private List<InventorySlot> slots = new List<InventorySlot>();
    
    [SerializeField] GameObject SlotObject;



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

        slots = new List<InventorySlot>();

        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        PopulateInventory();

        print($"Started, gd:{globalData}");

        canvas.CloseInventoryDisplay();
    }

    public void Setup()
    {
        print(globalData);
        if(globalData == null)
        {
            CanvasScript.Instance.OpenInventoryDisplay();
            CanvasScript.Instance.OpenEquipDisplay();
            CanvasScript.Instance.OpenShopDisplay();
            CanvasScript.Instance.OpenRetrievalDisplay();
            CanvasScript.Instance.HideSelectionBar();
        }
    }

    public void PopulateInventory()
    {
        ClearSlots();
        UpdateSize();
        int i = 0;
        foreach(Equip item in GlobalData.Instance.Inventory)
        {
            slots[i].AddItem(item, 0.25f);
            i += 1;
        }
    }

    public void PopulateRoster()
    {
        
    }

    public void ResetSellValues()
    {
        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slot.valueMultiplier = 0.25f;
        }
    }


    public void UpdateSize()
    {
        if(globalData == null)
        {
            Setup();
        }
        bool keepUpdating = true;

        while(keepUpdating)
        {
            if(GlobalData.Instance.Inventory.Count > slots.Count - 4)
            {
                AddRow();
            }
            else if(slots.Count > 16 && GlobalData.Instance.Inventory.Count < slots.Count - 8)
            {
                bool EmptyFinalRow = true;
                foreach(InventorySlot slot in slots.TakeLast(4))
                {
                    if(slot.item != null)
                    {
                        EmptyFinalRow = false;
                    }
                }

                if(EmptyFinalRow)
                {
                    RemoveRow(); 
                }
                else
                {
                    keepUpdating = false;
                }
            }
            else
            {
                keepUpdating = false;
            }
        }
    }

    public void AddRow()
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject slot = Instantiate(SlotObject);
            InventorySlot slotScript = slot.GetComponent<InventorySlot>();
            slotScript.ClearSlot();
            slots.Add(slotScript);
            slot.transform.SetParent(transform);
            slot.transform.localScale = new Vector3(1f,1f,1f);
        }
    }
    public void RemoveRow()
    {
        foreach(InventorySlot slot in slots.TakeLast(4))
        {
            slots.Remove(slot);
            Destroy(slot.gameObject);
        }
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
